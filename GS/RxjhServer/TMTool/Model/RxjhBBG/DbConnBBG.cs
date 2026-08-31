//namespace YulgangServer.RxjhServer.TMTool.Model.RxjhBBG
//{
//    using System;
//    using System.Data.Entity;
//    using System.ComponentModel.DataAnnotations.Schema;
//    using System.Linq;

//    public partial class DbConnBBG : DbContext
//    {
//        public DbConnBBG()
//            : base("name=DbConnBBG")
//        {
//        }

//        public virtual DbSet<ITEMSELL> ITEMSELLs { get; set; }
//        public virtual DbSet<ITEMSELL_ALphatest> ITEMSELL_ALphatest { get; set; }
//        public virtual DbSet<YZ_BoiCanh> YZ_BoiCanh { get; set; }
//        public virtual DbSet<YZ_EventGift> YZ_EventGift { get; set; }
//        public virtual DbSet<YZ_EvGiftDetail> YZ_EvGiftDetail { get; set; }
//        public virtual DbSet<YZ_EvGiftPoint> YZ_EvGiftPoint { get; set; }
//        public virtual DbSet<YZ_EvLogPoint> YZ_EvLogPoint { get; set; }
//        public virtual DbSet<YZ_EvRankPoint> YZ_EvRankPoint { get; set; }
//        public virtual DbSet<YZ_EvUserPoint> YZ_EvUserPoint { get; set; }
//        public virtual DbSet<QUAYSO> QUAYSOes { get; set; }

//        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
//        //{
//        //    modelBuilder.Entity<YZ_BoiCanh>()
//        //        .Property(e => e.FLD_PID)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EventGift>()
//        //        .Property(e => e.ID)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvGiftPoint>()
//        //        .Property(e => e.EventID)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvGiftPoint>()
//        //        .Property(e => e.IDItem)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvLogPoint>()
//        //        .Property(e => e.FLD_PID)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvLogPoint>()
//        //        .Property(e => e.FLD_Char)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvLogPoint>()
//        //        .Property(e => e.IDEvent)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvLogPoint>()
//        //        .Property(e => e.PRDID)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvRankPoint>()
//        //        .Property(e => e.IDEvent)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvUserPoint>()
//        //        .Property(e => e.IDEvent)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvUserPoint>()
//        //        .Property(e => e.FLD_PID)
//        //        .IsUnicode(false);

//        //    modelBuilder.Entity<YZ_EvUserPoint>()
//        //        .Property(e => e.FLD_Char)
//        //        .IsUnicode(false);
//        //}
//    }
//}
