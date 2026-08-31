using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;

namespace YulgangServer.RxjhServer.TMTool.Model
{
    public class QiGongModel
    {
        public int ID { get; set; }
        public string ItemID
        {
            get
            {
                return "8" + ID.ToString("D3") + "00";
            }
        }
        public string NameQiGong { get; set; }

        public int Class { get; set; }

        public string ClassName { get; set; }



        public QiGongModel(int id, string nameQiGong, int _class, string _className)
        {
            this.ID = id;
            this.NameQiGong = nameQiGong;
            this.Class = _class;
            this.ClassName = _className;
        }
    }
}
