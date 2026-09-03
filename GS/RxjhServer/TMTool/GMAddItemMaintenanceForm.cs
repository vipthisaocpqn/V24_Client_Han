using System;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer;

namespace ToolGM
{
    public sealed class GMAddItemMaintenanceForm : Form
    {
        private readonly Players player;
        private readonly FlowLayoutPanel actions;

        public GMAddItemMaintenanceForm(Players player)
        {
            this.player = player;
            Text = "Bảo trì dữ liệu nhân vật";
            ClientSize = new Size(420, 360);
            MinimumSize = new Size(420, 360);
            StartPosition = FormStartPosition.CenterParent;

            Label title = new Label
            {
                AutoSize = true,
                Location = new Point(12, 12),
                Text = player == null ? "Chưa chọn nhân vật" : "Nhân vật: " + player.UserName
            };
            Controls.Add(title);

            actions = new FlowLayoutPanel
            {
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                Location = new Point(12, 42),
                Size = new Size(390, 300),
                WrapContents = false
            };
            Controls.Add(actions);

            AddAction("Dọn toàn bộ túi đồ", "Dọn túi đồ?", ClearInventory);
            AddAction("Dọn toàn bộ trang bị đang mặc", "Dọn trang bị đang mặc?", ClearEquipped);
            AddAction("Dọn vật phẩm nhiệm vụ", "Dọn vật phẩm nhiệm vụ?", ClearQuestItems);
            AddAction("Dọn dữ liệu nhiệm vụ", "Dọn dữ liệu nhiệm vụ?", ClearQuestData);
            AddAction("Dọn trạng thái bổ sung", "Dọn trạng thái bổ sung?", ClearStatuses);
            AddAction("Dọn toàn bộ võ công", "Dọn toàn bộ võ công?", ClearSkills);
            AddAction("Dọn toàn bộ khí công", "Dọn toàn bộ khí công?", ClearQigong);
            AddAction("Dọn thuốc/trạng thái công cộng", "Dọn thuốc và trạng thái công cộng?", ClearPublicEffects);
        }

        private void AddAction(string text, string confirmation, Action action)
        {
            Button button = new Button
            {
                AutoSize = true,
                MinimumSize = new Size(360, 30),
                Text = text,
                Tag = new MaintenanceAction(confirmation, action)
            };
            button.Click += Action_Click;
            actions.Controls.Add(button);
        }

        private void Action_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            MaintenanceAction selected = (MaintenanceAction)button.Tag;
            if (player == null)
            {
                MessageBox.Show("Nhân vật đã thoát hoặc chưa được chọn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(selected.Confirmation, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                selected.Action();
                MessageBox.Show("Thao tác hoàn tất và đã lưu dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] Maintenance error [" + player.UserName + "]: " + ex.Message);
                MessageBox.Show("Thao tác thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCharacter()
        {
            player.LuuDuLieuNhanVat();
            player.UpdateMoneyAndWeight();
            player.UpdateExperienceAndTraining();
            player.UpdateSkillsAndStatus();
            player.更新人物数据(player);
            // 广播 chỉ chạy khi client còn kết nối — player offline sẽ throw
            // làm cả thao tác báo thất bại dù dữ liệu đã lưu.
            if (player.Client != null)
            {
                player.更新广播人物数据();
            }
            player.更新装备效果();
            player.CalculateCharacterEquipmentData();
            player.更新HP_MP_SP();
            player.清空辅助状态();
        }

        private void ClearInventory()
        {
            // 清理背包 GIỮ lại theo thiết kế server gốc: item đã khóa, item VIP,
            // vũ khí hệ thống Anh Hùng. Đếm số ô còn item sau khi dọn để GM biết
            // những gì còn lại là item được bảo vệ chứ không phải lỗi.
            player.清理背包();
            RefreshCharacter();
            int conLai = 0;
            for (int i = 0; i < 36; i++)
            {
                if (player.TuiOTrangBi[i].Get物品ID > 0)
                {
                    conLai++;
                }
            }
            MessageBox.Show("Đã dọn túi đồ xong. Vùng 36 ô chính còn " + conLai +
                " ô có item (item khóa/VIP được 清理背包 bảo vệ theo thiết kế server).",
                "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearEquipped()
        {
            for (int index = 0; index < player.TrangBiDaMacTrongO.Length; index++)
            {
                player.TrangBiDaMacTrongO[index].物品_byte = new byte[World.数据库单个物品大小];
            }
            RefreshCharacter();
        }

        private void ClearQuestItems()
        {
            for (int index = 0; index < player.VatPhamNhiemVu.Length; index++)
            {
                player.VatPhamNhiemVu[index].物品_byte = new byte[World.数据库单个物品大小];
            }
            player.发送任务物品列表();
            RefreshCharacter();
        }

        private void ClearQuestData()
        {
            player.NhiemVu.Clear();
            player.更新人物任务();
            RefreshCharacter();
        }

        private void ClearStatuses()
        {
            // Snapshot danh sách trước khi gọi 时间结束事件() — hàm này có thể tự xóa
            // trạng thái khỏi dictionary; foreach trực tiếp trên Values sẽ ném
            // InvalidOperationException (Collection was modified).
            if (player.DanhSachTrangThaiThem != null && player.DanhSachTrangThaiThem.Count > 0)
            {
                LoaiTrangThaiThem[] snapshot = new LoaiTrangThaiThem[player.DanhSachTrangThaiThem.Values.Count];
                player.DanhSachTrangThaiThem.Values.CopyTo(snapshot, 0);
                foreach (LoaiTrangThaiThem status in snapshot)
                {
                    try
                    {
                        if (status.FLD_PID != 1008001043 && status.FLD_PID != 1008001042)
                        {
                            status.时间结束事件();
                        }
                    }
                    catch (Exception ex)
                    {
                        Form1.WriteLine(1, "[Tool GM] ClearStatus pid=" + status.FLD_PID + " erro: " + ex.Message);
                    }
                }
            }
            if (player.DanhSachTrangThaiThemMoi != null)
            {
                player.清空追加状态New列表();
            }
            RefreshCharacter();
        }

        private void ClearSkills()
        {
            player.VoCongMoi = new LoaiVoCong[5, 32];
            RefreshCharacter();
        }

        private void ClearQigong()
        {
            player.气功Clear();
            player.NangCapKhiCongThangThien.Clear();
            player.更新气功();
            RefreshCharacter();
        }

        private void ClearPublicEffects()
        {
            player.ThuocCongCong.Clear();
            RefreshCharacter();
        }

        private sealed class MaintenanceAction
        {
            public readonly string Confirmation;
            public readonly Action Action;

            public MaintenanceAction(string confirmation, Action action)
            {
                Confirmation = confirmation;
                Action = action;
            }
        }
    }
}
