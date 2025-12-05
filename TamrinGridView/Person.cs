using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamrinGridView
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public Genders Gender { get; set; }
        public string GenderInFarsi
        {
            get
            {
                switch(Gender)
                {
                    case Genders.Man:
                        return "آقا";
                    case Genders.Woman:
                        return "خانم";
                    default:
                        return "نامشخص";
                }
            }
        }
        public OperationResult Validate()
        {
            string message = "Fals";
            if(string.IsNullOrEmpty(FirstName))
            {
                return OperationResult.Faild(message);
            }
            if(FirstName.Length<2)
            {
                return OperationResult.Faild(message);
            }
            return OperationResult.Success();
        }
    }
}
