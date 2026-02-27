using CinemaTicketSystem;
using System.Diagnostics;
namespace TestCinema
{
    public class UnitTest1
    {
        const int ticket_ordinary = 300;
        const int priceChild = 180;
        const int pricePensioner = 150;
        const int priceStudent = 240;
        const int priceMorning = 255;
        const int priceWednesday = 210;
        const int VIP = 600;

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)] //возраст на границах скидок
        public void CalculatePrice_Ticket_Free(int age) // бесплатные билеты до 6 лет
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = age;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(0, actualPrice);

        }

        [Theory]
        [InlineData(6)]
        [InlineData(12)]
        [InlineData(17)] //возраст на границах скидок
        public void CalculatePrice_Ticket_Chield(int age) //детские билеты
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = age;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(priceChild, actualPrice);

        }

        [Theory]
        [InlineData(18)] //возраст на границах скидок
        [InlineData(40)]
        [InlineData(25)]
        [InlineData(24)]
        [InlineData(64)] //возраст на границах скидок
        public void CalculatePrice_Ticket_Ordinary(int age) //обычный билет без скидок
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = age;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(ticket_ordinary, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_Pensioner () //скидка для пенсионеров
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 67;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(pricePensioner, actualPrice);

        }

        [Fact]
        public void CalculatePrice_Ticket_Wendnesday() //билет по средам
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 40;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Wednesday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(priceWednesday, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_Morning() //билет по утрам
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 40;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(10);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(priceMorning, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_VIP_Ordinary() //билет VIP обычный по возрасту
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 40;
            request.IsStudent = false;
            request.IsVip = true;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(VIP, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_VIP_Chield() //билет VIP для детей
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 7;
            request.IsStudent = false;
            request.IsVip = true;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(360, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_VIP_Pensioner() //билет VIP для пенсионеров
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 68;
            request.IsStudent = false;
            request.IsVip = true;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(300, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_VIP_Morning() //билет VIP по утрам
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 40;
            request.IsStudent = false;
            request.IsVip = true;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(10);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(510, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_VIP_Wendnesday() //билет VIP по средам
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 40;
            request.IsStudent = false;
            request.IsVip = true;
            request.Day = DayOfWeek.Wednesday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(420, actualPrice);

        }
        [Fact]
        public void CalculatePrice_Ticket_VIP_Student() //билет VIP для студента
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 20;
            request.IsStudent = true;
            request.IsVip = true;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(480, actualPrice);

        }

        [Theory]
        [InlineData(18)] //возраст на границах скидок
        [InlineData(20)]
        [InlineData(25)]//возраст на границах скидок
        public void CalculatePrice_Ticket_Studient(int age) //билет для студента
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = age;
            request.IsStudent = true;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(priceStudent, actualPrice);

        }
        [Theory]
        [InlineData(16, priceChild)]
        [InlineData(26, ticket_ordinary)]// прошел
        [InlineData(67, pricePensioner)]
        public void CalculatePrice_Ticket_Student_notAgeRange(int age, int Price) //билет для студента за диапозоном возраста
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = age;
            request.IsStudent = true;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(Price, actualPrice);
        }


        [Theory]
        [InlineData(47, true, false, DayOfWeek.Wednesday, 10, priceWednesday)] // Студент, среда, утро
        [InlineData(40, false, false, DayOfWeek.Wednesday, 10, priceWednesday)] // Среда , утро
        public void CalculatePrice_Ticket_Max_Sale(int age,bool isStudent,bool isVip,DayOfWeek day,int Hours,decimal Price) //билет по максимальной скидке
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = age;
            request.IsStudent = isStudent;
            request.IsVip = isVip;
            request.Day = day;
            request.SessionTime = TimeSpan.FromHours(Hours);

            var actualPrice = price.CalculatePrice(request);
            Assert.Equal(Price, actualPrice);

        }
        
        //Исключения

        [Fact]
        public void RequestForIsNull()
        {
            var price = new TicketPriceCalculator();
            //var request = new TicketRequest();

            Assert.Throws<ArgumentNullException>(() => price.CalculatePrice(null));
        }

        [Fact]
        public void Test_Age_over_120years()
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = 121;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(17);
            Assert.Throws<ArgumentOutOfRangeException>(() => price.CalculatePrice(request));
        }
        [Fact]
        public void Test_Age_isa_negative_number()
        {
            var price = new TicketPriceCalculator();
            var request = new TicketRequest();

            request.Age = -1;
            request.IsStudent = false;
            request.IsVip = false;
            request.Day = DayOfWeek.Monday;
            request.SessionTime = TimeSpan.FromHours(12.00);
            Assert.Throws<ArgumentOutOfRangeException>(() => price.CalculatePrice(request));
        }
    }
}