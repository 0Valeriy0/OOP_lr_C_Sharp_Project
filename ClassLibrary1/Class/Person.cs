using lr_1_zd_3.Interface;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace ClassLibrary1.Class
{
    public abstract class Person: IPerson, ISortableBySurname
    {
        // Атрибути [JsonPropertyName] і [XmlElement] задають назву поля у JSON- та XML-файлі,
        // а [JsonPropertyOrder] — порядок полів у JSON (спершу ПІБ, потім інші дані)
        [JsonPropertyName("Прізвище")]
        [JsonPropertyOrder(1)]
        [XmlElement("Прізвище")]
        public string Surname { get; set; }

        [JsonPropertyName("Імʼя")]
        [JsonPropertyOrder(2)]
        [XmlElement("Імʼя")]
        public string Name { get; set; }

        [JsonPropertyName("ПоБатькові")]
        [JsonPropertyOrder(3)]
        [XmlElement("ПоБатькові")]
        public string Pobatkovi { get; set; }

        [JsonPropertyName("ДатаНародження")]
        [JsonPropertyOrder(4)]
        // DataType = "date": у XML записується лише дата, без часу (1964-05-16)
        [XmlElement("ДатаНародження", DataType = "date")]
        public DateTime BirthDate { get; set; }

        [JsonPropertyName("ВидСпорту")]
        [JsonPropertyOrder(5)]
        [XmlElement("ВидСпорту")]
        public string Sport { get; set; }

        // Вік обчислюється з дати народження, тому у файл його не записуємо
        [JsonIgnore]
        [XmlIgnore]
        public int Age => CalculateAge();

        public Person()
        { }
        public Person( string name,  string surname,string pobatkovi,   DateTime birthDate, string sport )
        {
            Name = name;
            Surname = surname;
            Pobatkovi = pobatkovi;
            BirthDate = birthDate;
            Sport = sport;


        }
        public void SortBySurname<T>(List<T> people) where T : Person
        {
            people.Sort((x, y) => String.Compare(x.Surname, y.Surname));
        
        }
        public int CalculateAge()
        {
            return BirthDate.Age();
        }
        public virtual string ShowInfo()
        {
            string message = $"ПІБ: {Surname} {Name} {Pobatkovi}\n" +
                             $"Дата народження: {BirthDate:dd.MM.yyyy}\n" +
                             $"Повний вік: {CalculateAge()} р.\n" +
                             $"Вид спорту: {Sport}";
            return message;
        }

    }
}
