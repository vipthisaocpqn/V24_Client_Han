namespace RxjhServer
{
    public class X_Thuoc_Tinh
    {
        public double _FLD_ThemVao1;

        public double _FLD_ThemVao2;

        public double FLD_ThemVao1
        {
            get
            {
                return _FLD_ThemVao1;
            }
            set
            {
                _FLD_ThemVao1 = value;
            }
        }

        public double FLD_ThemVao2
        {
            get
            {
                return _FLD_ThemVao2;
            }
            set
            {
                _FLD_ThemVao2 = value;
            }
        }

        public X_Thuoc_Tinh(double double_0, double double_1)
        {
            FLD_ThemVao1 = double_0;
            FLD_ThemVao2 = double_1;
        }
    }
}
