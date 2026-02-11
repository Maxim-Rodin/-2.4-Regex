using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows;


namespace лаба_2._4_Regex
{
   
    public partial class MainWindow : Window
    {
        
        public class Auto
        {
            public string Name { get; set; }

            public double Price { get; set; }

            public string Data { get; set; }

            public Auto()
            {
                Name = string.Empty;
                Price = 0;
                Data = string.Empty;
            }
            public Auto(string name, double price ,string data)
            {
                Name=name; Price=price; Data=data;
            }
            public override string ToString()
            {
                return $"{Name} ,{Price},{Data}";
            }
        }
        public MainWindow()
        {
            InitializeComponent();
        }

        private  void startBtn_Click(object sender, RoutedEventArgs e)
        {
            var Carlist = new List<Auto>();
            using  (WebClient client = new WebClient())
            {
                string html = File.ReadAllText(@"C:\Users\GAVRISH666\source\repos\лаба 2.4 Regex\лаба 2.4 Regex\HTMLPage1.html");
                MatchCollection nameMatch = Regex.Matches(html, "<h2>(.*?)</h2>");
                MatchCollection priceMacth = Regex.Matches(html, @"<p class=""price"">Цена:\s*(.*?)</p>");
                MatchCollection dataMatch = Regex.Matches(html, "<p class=\"year\">Год?(.*?)</p>");
                for(int i = 0; i < Math.Min(Math.Min(nameMatch.Count, priceMacth.Count), dataMatch.Count); i++)
                {
                    string name =  nameMatch[i].Groups[1].Value;
                    string priceStr = priceMacth[i].Groups[1].Value.Trim();

                    
                    priceStr = Regex.Replace(priceStr, @"[^\d,.]", ""); 
                    priceStr = priceStr.Replace(",", "");

                    double price = 0;
                    if (!double.TryParse(priceStr, out price))
                    {
                        
                        price = 0;
                    }
                    string data = dataMatch[i].Groups[1].Value;
                    string result =Regex.Replace(data ,@"[^0-9]", "");
                    
                    Carlist.Add(new Auto(name, price, result));
                }

                foreach (var car in Carlist)
                {
                    listbox1.Items.Add(car.ToString());
                }
            }

        }
    }
}
