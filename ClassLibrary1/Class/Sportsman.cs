using lr_1_zd_3.Interface;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ClassLibrary1.Class
{
    public class Sportsman : Person, ITrainingBooking
    {
        [JsonPropertyName("Розряд")]
        [JsonPropertyOrder(6)]
        public string SportRank { get; set; }

        [JsonPropertyName("ПризовіМісця")]
        [JsonPropertyOrder(7)]
        public int PrizePlaces { get; set; }

        [JsonPropertyName("МедичнаКартка")]
        [JsonPropertyOrder(8)]
        public MedicalCard MedicalCard { get; set; }

        // Конструктор без параметрів
        public Sportsman()
        {
            MedicalCard = new MedicalCard();
        }
        // Конструктор з параметрами
        public Sportsman(string name, string surname, string pobatkovi, string sport, string sportRank, DateTime birthDate, int prizePlaces) :base(name,surname,pobatkovi,birthDate, sport)
        {
            SportRank = sportRank;
            PrizePlaces = prizePlaces;
            MedicalCard = new MedicalCard();
        }
        public static Sportsman operator ++(Sportsman sportsman)
        {
            sportsman.PrizePlaces++;
            return sportsman;
        }
        public static Sportsman operator --(Sportsman sportsman) {
            if (sportsman.PrizePlaces > 0)
            {
                sportsman.PrizePlaces--;
            }
            return sportsman;

        }
        public static bool operator > (Sportsman sportsman1, Sportsman sportsman2)
        {
            return string.Compare(sportsman1.Name, sportsman2.Name) > 0;
        }
        public static bool operator <(Sportsman sportsman1, Sportsman sportsman2)
        {
            return string.Compare(sportsman1.Name, sportsman2.Name) < 0;
        }

        public bool SignUpForTraining(Coach coach, DateTime date)
        {
            if (coach == null)
            {
                return false;
            }

            // Перевіряємо, чи збігаються види спорту
            if (Sport != coach.Sport)
            {
                return false;
            }

            // Перевіряємо дату
            if (date.Date < DateTime.Today)
            {
                return false;
            }

            return true;
        }
        public override string ShowInfo()
        {
            string message = $"Спортсмен: {Surname} {Name} {Pobatkovi}\n" +
                             $"Дата народження: {BirthDate:dd.MM.yyyy}\n" +
                             $"Вік: {CalculateAge()} р.\n" +
                             $"Вид спорту: {Sport}\n" +
                             $"Спортивний розряд: {SportRank}\n" +
                             $"Кількість призових місць: {PrizePlaces}\n" +
                             $"--- Медична картка ---\n" +
                   $"Група крові: {MedicalCard.BloodGroup}\n" +
                   $"Допуск до змагань: {(MedicalCard.HasAccessToCompete ? "Допущено" : "Не допущено")}\n" +
                   $"Останній медогляд: {MedicalCard.InspectationDate:dd.MM.yyyy}";
            return message;
        }

    }
}
