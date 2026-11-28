using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ClassLibrary1.Class
{
    public class MedicalCard
    {
        [JsonPropertyName("ГрупаКрові")]
        public string BloodGroup { get; set; }

        [JsonPropertyName("ДопускДоЗмагань")]
        public bool HasAccessToCompete { get; set; }

        [JsonPropertyName("ДатаМедогляду")]
        public DateTime InspectationDate { get; set; }

        public MedicalCard() {
            BloodGroup = "Невідома";
            HasAccessToCompete = false;
            InspectationDate = DateTime.Today;
        }

        public MedicalCard(string _bloodGroup, bool _hadAccessToCompete, DateTime inspectationDAte) {
            BloodGroup = _bloodGroup;
            HasAccessToCompete = _hadAccessToCompete;
            InspectationDate = inspectationDAte;
        }



    }
}
