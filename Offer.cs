using System;

namespace SupershopManagementSystem
{
    public class Offer
    {
        public int OfferID { get; set; }
        public string ItemName { get; set; }
        public string OfferType { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime ExpiryDate { get; set; }

        public int ProductID { get; set; }

        public decimal CalculateDiscount(decimal unitPrice, int quantity)
        {
            decimal lineValue = unitPrice * quantity;
            decimal discount = 0;

            if (OfferType == "Percentage")
            {
                discount = lineValue * DiscountValue / 100;
            }
            else
            {
                discount = DiscountValue * quantity;
            }

            if (discount > lineValue)
            {
                discount = lineValue;
            }

            return Math.Round(discount, 2);
        }

        public string GetOfferText()
        {
            if (OfferType == "Percentage")
            {
                return DiscountValue.ToString("0.##") + "% off";
            }

            return "Tk " + DiscountValue.ToString("0.00") + " off";
        }
    }
}
