//using HelperTools;
//using RxjhServer;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using YulgangServer.RxjhServer.TMTool.Model.RxjhBBG;

//namespace YulgangServer.RxjhServer.TMTool.DAO
//{
//    public class BoiCanhDAO
//    {
//        private DbConnBBG db = new DbConnBBG();


//        public void LoadDataBoiCanh(Players p_Player, int loaiBoiCanh, byte[] color1, byte[] color2)
//        {
//            byte[] dst = BitConverter.GetBytes(2);
//            byte[] buffer2 = BitConverter.GetBytes(loaiBoiCanh);
//            //byte[] buffer3 = new byte[4];
//            //byte[] buffer4 = new byte[4];
//            //byte[] buffer5 = BitConverter.GetBytes(-1);
//            //byte[] buffer6 = BitConverter.GetBytes(-1);
//            int typee = 2;
//            Buffer.BlockCopy(dst, 0, p_Player.NameType, 16 * typee, 4);
//            Buffer.BlockCopy(buffer2, 0, p_Player.NameType, (16 * typee) + 4, 4);
//            Buffer.BlockCopy(color1, 0, p_Player.NameType, (16 * typee) + 8, 4);
//            Buffer.BlockCopy(color2, 0, p_Player.NameType, (16 * typee) + 12, 4);
//            string hex = "AA552100006000721710000000000003000000CCCCFFFFFF5000FF0000000000000000000055AA";
//            byte[] buffer7 = Converter.hexStringToByte(hex);
//            Buffer.BlockCopy(dst, 0, buffer7, 11, 4);
//            Buffer.BlockCopy(buffer2, 0, buffer7, 15, 4);
//            Buffer.BlockCopy(color1, 0, buffer7, 19, 4);
//            Buffer.BlockCopy(color2, 0, buffer7, 23, 4);
//            Buffer.BlockCopy(BitConverter.GetBytes(p_Player.UserSessionID), 0, buffer7, 5, 2);
//            if (p_Player.Client != null)
//            {
//                p_Player.Client.Send多包(buffer7, buffer7.Length);
//            }
//            p_Player.发送当前范围广播数据多包(buffer7, buffer7.Length);
//        }

//        public int SaveDataBoiCanh(Players p_Player, int days, int loaiBoiCanh, byte[] color1, byte[] color2)
//        {
//            LoadDataBoiCanh(p_Player, loaiBoiCanh, color1, color2);
//            var model = db.YZ_BoiCanh.Where(m => m.FLD_NAME.Equals(p_Player.UserName) && m.FLD_PID.Equals(p_Player.Userid)).FirstOrDefault();
//            if (model != null)
//            {
//                model.FromDate = DateTime.Now;
//                model.ToDate = DateTime.Now.AddDays(days);
//                model.TYPE = loaiBoiCanh;
//            }
//            else
//            {
//                var test = new YZ_BoiCanh();
//                test.FLD_NAME = p_Player.UserName;
//                test.FLD_PID = p_Player.Userid;
//                test.FromDate = DateTime.Now;
//                test.ToDate = DateTime.Now.AddDays(days);
//                test.TYPE = loaiBoiCanh;
//                db.YZ_BoiCanh.Add(test);
//            }
//            return db.SaveChanges();
//        }

//        public List<YZ_BoiCanh> GetListOverExpire()
//        {
//            List<YZ_BoiCanh> lstResult = db.YZ_BoiCanh.Where(m => m.ToDate <= DateTime.Now).ToList();
//            return lstResult;
//        }

//        public void DeleteBoiCanh(Players p_Player, int id)
//        {
//            LoadDataBoiCanh(p_Player, 0, BitConverter.GetBytes(-1), BitConverter.GetBytes(-1));
//            //delete
//            var model = db.YZ_BoiCanh.Find(id);
//            db.YZ_BoiCanh.Remove(model);
//            db.SaveChanges();
//        }

//        public List<YZ_BoiCanh> GetAllList()
//        {
//            var model = db.YZ_BoiCanh.OrderBy(m => m.ToDate).ToList();
//            return model;
//        }

//        public int DeleteBoiCanh(Players p_Player)
//        {
//            var model = db.YZ_BoiCanh.Where(m => m.FLD_NAME.Equals(p_Player.UserName) && m.FLD_PID.Equals(p_Player.Userid)).FirstOrDefault();
//            if (model != null)
//            {
//                db.YZ_BoiCanh.Remove(model);
//                return db.SaveChanges();
//            }
//            return -1;
//        }
//    }
//}
