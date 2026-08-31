//namespace YulgangServer.RxjhServer.TMTool.Model.RxjhBBG
//{
//    using System;
//    using System.Collections.Generic;
//    using System.ComponentModel.DataAnnotations;
//    using System.ComponentModel.DataAnnotations.Schema;
//    using System.Data.Entity.Spatial;

//    [Table("QUAYSO")]
//    public partial class QUAYSO
//    {
//        public int? FLD_PID { get; set; }

//        [StringLength(1000)]
//        public string FLD_NAME { get; set; }

//        [Key]
//        [Column(Order = 0)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_MAGIC1 { get; set; }

//        [Key]
//        [Column(Order = 1)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_MAGIC2 { get; set; }

//        [Key]
//        [Column(Order = 2)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_MAGIC3 { get; set; }

//        [Key]
//        [Column(Order = 3)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_MAGIC4 { get; set; }

//        [Key]
//        [Column(Order = 4)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_MAGIC5 { get; set; }

//        [Key]
//        [Column(Order = 5)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_初级附魂 { get; set; }

//        [Key]
//        [Column(Order = 6)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_进化 { get; set; }

//        [Key]
//        [Column(Order = 7)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_中级附魂 { get; set; }

//        [Key]
//        [Column(Order = 8)]
//        [DatabaseGenerated(DatabaseGeneratedOption.None)]
//        public int FLD_是否绑定 { get; set; }

//        [StringLength(1000)]
//        public string FLD_DESC { get; set; }
//    }
//}
