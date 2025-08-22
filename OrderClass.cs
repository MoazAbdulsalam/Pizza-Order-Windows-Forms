using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizza_Project
{
    public class OrderClass
    {
        public enum eSize { eSmall = 1, eMedium, eLarge };
        public enum eCrustType { eThinCrust=1, eThickCrust }
        public enum eWhereToEat { eEatIn=1, eTakeOut }
        public enum eToppings
        {
            eExtraCheese = 1,
            eMushrooms = 2,
            eTomamoes = 4,
            eOnion = 8,
            eOlives = 16,
            ePeppers = 32
        }
        public eSize PizzaSize { get; set; }
        public eCrustType PizzaCrustType { get; set; }
        public eWhereToEat WhereToEatPizza { get; set; }
        public int PizzaTopping { get; set; }
        public int PizzaPrice { get; set; }

        public string SizeToString()
        {

            switch (PizzaSize)
            {
                case eSize.eLarge:
                    return "Large";
                case eSize.eMedium:
                    return "Medium";
                case eSize.eSmall:
                    return "Small";
                default:
                    return null;

            }

        }
        public string eCrustTypeToString()
        {

            switch (PizzaCrustType)
            {
                case eCrustType.eThinCrust:
                    return "Thin Crust";
                case eCrustType.eThickCrust:
                    return "Thick Crust";

                default:
                    return null;

            }

        }
        public string eWhereToEatToString()
        {

            switch (WhereToEatPizza)
            {
                case eWhereToEat.eEatIn:
                    return "Eat In";
                case eWhereToEat.eTakeOut:
                    return "Take Out";

                default:
                    return null;

            }

        }
        public string eToppingsToString()
        {
            if (PizzaTopping == 0)
                return "No Toppings";

            List<string> toppingsList = new List<string>();
            if ((PizzaTopping & (int)eToppings.eExtraCheese) == (int)eToppings.eExtraCheese)
                toppingsList.Add("Extra Cheese");
            if ((PizzaTopping & (int)eToppings.eMushrooms) == (int)eToppings.eMushrooms)
                toppingsList.Add("Mushrooms");
            if ((PizzaTopping & (int)eToppings.eTomamoes) == (int)eToppings.eTomamoes)
                toppingsList.Add("Tomatoes");
            if ((PizzaTopping & (int)eToppings.eOnion) == (int)eToppings.eOnion)
                toppingsList.Add("Onion");
            if ((PizzaTopping & (int)eToppings.eOlives) == (int)eToppings.eOlives)
                toppingsList.Add("Olives");
            if ((PizzaTopping & (int)eToppings.ePeppers) == (int)eToppings.ePeppers)
                toppingsList.Add("Peppers");

            return string.Join(", ", toppingsList);

        }

        

    }
}
