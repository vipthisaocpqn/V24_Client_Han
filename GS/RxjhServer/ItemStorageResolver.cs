using System;

namespace RxjhServer
{
    public static class ItemStorageResolver
    {
        public const int Equipped = 0;
        public const int SupportEquipment = 1;
        public const int Inventory = 3;
        public const int PersonalWarehouse = 4;
        public const int SharedWarehouse = 5;
        public const int QuestInventory = 6;
        public const int PetEquipment = 8;
        public const int PetWarehouse = 9;
        public const int DivineEquipment = 10;
        public const int CloakBag = 11;
        public const int FusionBag = 12;
        public const int SpiritGemBag = 13;
        public const int SpiritWarehouse = 14;

        public static LoaiVatPham Get(Players player, int storageType, int index)
        {
            if (player == null || index < 0)
            {
                return null;
            }

            try
            {
                switch (storageType)
                {
                    case Equipped:
                        return GetAt(player.TrangBiDaMacTrongO, index);
                    case SupportEquipment:
                        return GetAt(player.TrangBiOHoTro, index);
                    case Inventory:
                        return GetAt(player.TuiOTrangBi, index);
                    case PersonalWarehouse:
                        return GetAt(player.KhoLuuRieng, index);
                    case SharedWarehouse:
                        return GetAt(player.KhoLuuChung, index);
                    case PetEquipment:
                        return player.人物灵兽 == null ? null : GetAt(player.人物灵兽.宠物装备栏, index);
                    case PetWarehouse:
                        return GetAt(player.灵宠仓库, index);
                    case DivineEquipment:
                        return GetAt(player.TrangBiONgoc, index);
                    case CloakBag:
                        return GetAt(player.BaLoAoChoang, index);
                    case FusionBag:
                        return GetAt(player.TuiBaLoHangTapHoa, index);
                    case SpiritGemBag:
                        return GetAt(player.TuiNgocTinhThan, index);
                    case SpiritWarehouse:
                        return GetAt(player.灵兽仓库, index);
                    default:
                        return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
        }

        public static LoaiVatPhamNhiemVu GetQuest(Players player, int index)
        {
            if (player == null || player.VatPhamNhiemVu == null || index < 0 || index >= player.VatPhamNhiemVu.Length)
            {
                return null;
            }

            return player.VatPhamNhiemVu[index];
        }

        public static bool ClearQuest(Players player, int index)
        {
            LoaiVatPhamNhiemVu item = GetQuest(player, index);
            if (item == null)
            {
                return false;
            }

            item.物品_byte = new byte[World.数据库单个物品大小];
            player.更新人物数据(player);
            player.发送任务物品列表();
            player.LuuDuLieuNhanVat();
            return true;
        }

        public static bool Clear(Players player, int storageType, int index)
        {
            LoaiVatPham item = Get(player, storageType, index);
            if (item == null)
            {
                return false;
            }

            item.物品_byte = new byte[World.数据库单个物品大小];
            Refresh(player, storageType);
            player.LuuDuLieuNhanVat();
            return true;
        }

        public static void Refresh(Players player, int storageType)
        {
            if (player == null)
            {
                return;
            }

            switch (storageType)
            {
                case Equipped:
                case SupportEquipment:
                case DivineEquipment:
                    player.InitializeEquippedItems();
                    player.更新装备效果();
                    break;
                case Inventory:
                    player.初始化装备篮包裹();
                    break;
                case PersonalWarehouse:
                    player.初始化个人仓库();
                    break;
                case SharedWarehouse:
                    player.初始化综合仓库();
                    break;
                case PetEquipment:
                    player.更新灵兽初始话装备篮包裹();
                    break;
                case PetWarehouse:
                    player.初始化灵宠仓库();
                    break;
                case CloakBag:
                    player.初始化披风行囊();
                    break;
                case FusionBag:
                    // Hợp tổ/event bag is a separate 24-slot storage.  The
                    // previous fall-through refreshed the 96-slot inventory,
                    // leaving the event tab stale after a GM edit or a shop
                    // operation.
                    if (player.Client != null && player.Client.LaV25)
                    {
                        Form1.WriteLine(7, "V25ITEM_REFRESH|storage=FusionBag|action=初始化杂货行囊包裹|slots=" + (player.TuiBaLoHangTapHoa == null ? 0 : player.TuiBaLoHangTapHoa.Length));
                    }
                    player.初始化杂货行囊包裹();
                    break;
                case SpiritGemBag:
                    // Ngọc tinh thần has its own compressed 0x0071 subtype;
                    // refreshing the main bag cannot make this tab visible or
                    // update its contents.
                    if (player.Client != null && player.Client.LaV25)
                    {
                        Form1.WriteLine(7, "V25ITEM_REFRESH|storage=SpiritGemBag|action=初始化凝神珠包裹|slots=" + (player.TuiNgocTinhThan == null ? 0 : player.TuiNgocTinhThan.Length));
                    }
                    player.初始化凝神珠包裹();
                    break;
                case SpiritWarehouse:
                    player.初始化灵兽仓库();
                    break;
            }
        }

        private static LoaiVatPham GetAt(LoaiVatPham[] items, int index)
        {
            return items != null && index < items.Length ? items[index] : null;
        }
    }
}
