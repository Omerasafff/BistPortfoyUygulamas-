using System.ComponentModel.DataAnnotations;

namespace BistPortfoyUygulaması.Attributes
{
    public class BuyukHarfleBaslarAttribute : ValidationAttribute
    {
        public BuyukHarfleBaslarAttribute() : base("{0} büyük harfle başlamalıdır.")
        {
        }

        public override bool IsValid(object? value)
        {
            if (value is not string str || string.IsNullOrWhiteSpace(str))
            {
                return true; // Boşluğu [Required] yakalar
            }

            return char.IsUpper(str.Trim()[0]);
        }
    }
}