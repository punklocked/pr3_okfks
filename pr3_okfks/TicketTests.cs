using CinemaTicketSystem;

namespace pr3_okfks
{
    public class TicketTests
    {
        const int babyDiscount = 100; // Проценты (до 6 лет)
        const int basePrice = 300;
        const int childDiscount = 40; // Проценты (6-17 лет)
        const int edlerDiscount = 50; // Проценты (65+ лет)
        const int studentDiscount = 20; // Проценты (18-25 лет)
        const int morningDiscount = 15; // Проценты (до 12:00)
        const int wednesdayDiscount = 30; // Проценты (среда)

        [Fact]
        public void CalculatePrice_BaseTicket_Return_300()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };

            var calculate = new TicketPriceCalculator();

            decimal price = calculate.CalculatePrice(ticketRequest);

            Assert.Equal(basePrice, price);
        }

        [Fact]
        public void CalculatePrice_BabyTicket_Return_0()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 5,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };

            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(0, price);
        }

        [Fact]
        public void CalculatePrice_ChildTicket_Return_180() // Дефект, вернул 210 хотя должен 180
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 10,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(180, price);
        }

        [Fact]
        public void CalculatePrice_StudentTicket_Return_240()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = true,
                Age = 20,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(240, price);
        }

        [Fact]
        public void CalculatePrice_WednesdayTicket_Return_210()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Wednesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(210, price);
        }

        [Fact]
        public void CalculatePrice_MorningTicket_Return_255()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(10, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(255, price);
        }

        [Fact]
        public void CalculatePrice_VIPTicket_ReturnDouble()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };

            var ticketRequestVip = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = true
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            decimal priceVip = calculate.CalculatePrice(ticketRequestVip);

            Assert.Equal(priceVip, price * 2);
        }

        [Fact]
        public void CalculatePrice_ElderlyTicket_Return_150() // Дефект, вернул 300 хотя должен 150
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 70,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(150, price);
        }

        [Fact]
        public void CalculatePrice_StudentMorningWednesdayTicket_Return_210()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = true,
                Age = 20,
                SessionTime = new TimeSpan(10, 0, 0),
                Day = DayOfWeek.Wednesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(210, price);
        }

        [Fact]
        public void CalculatePrice_MorningWednesdayTicket_Return_210()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(10, 0, 0),
                Day = DayOfWeek.Wednesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(210, price);
        }

        [Fact]
        public void CalculatePrice_BabyMorningWednesdayTicket_Return_0()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 5,
                SessionTime = new TimeSpan(10, 0, 0),
                Day = DayOfWeek.Wednesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(0, price);
        }

        [Fact]
        public void CalculatePrice_VIPWednesdayTicket_Return_420()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Wednesday,
                IsVip = true
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(420, price);
        }

        [Fact]
        public void CalcualtePrice_MaxDiscountTicket_Return_150() // Дефект, должен был вернуть 150, а вернул 210
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 70,
                SessionTime = new TimeSpan(10, 0, 0),
                Day = DayOfWeek.Wednesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(150, price);
        }

        [Fact]
        public void CalculatePrice_BabyMaxDiscountTicket_Return_0()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 5,
                SessionTime = new TimeSpan(10, 0, 0),
                Day = DayOfWeek.Wednesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(0, price);
        }

        [Fact]
        public void CalculatePrice_BabyBorderAgeTicket_Return_0()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 5,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(0, price);
        }

        [Fact]
        public void CalculatePrice_StudentFalseMinBorderAgeTicket_NotReturn_240()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 17,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.NotEqual(0, price);
        }

        [Fact]
        public void CalculatePrice_StudentMinBorderAgeTicket_Return_240()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = true,
                Age = 18,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(240, price);
        }

        [Fact]
        public void CalculatePrice_StudentFalseMaxBorderAgeTicket_NotReturn_240()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = true,
                Age = 26,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.NotEqual(240, price);
        }

        [Fact]
        public void CalculatePrice_StudentMaxBorderAgeTicket_Return_240()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = true,
                Age = 25,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(240, price);
        }

        [Fact]
        public void CalculatePrice_MorningBorderTimeTicket_Return_255()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 40,
                SessionTime = new TimeSpan(11, 59, 59),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(255, price);
        }

        [Fact]
        public void CalculatePrice_MinAgeBaseTicket_Return_0()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 0,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(0, price);
        }

        [Fact]
        public void CalculatePrice_MaxAgeBaseTicket_Return_300()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 120,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            decimal price = calculate.CalculatePrice(ticketRequest);
            Assert.Equal(300, price);
        }

        [Fact]
        public void CalculatePrice_NullInputs_Return_Exception()
        {
            var calculate = new TicketPriceCalculator();
            Assert.Throws<ArgumentNullException>(() => calculate.CalculatePrice(null));
        }

        [Fact]
        public void CalculatePrice_NegativeAge_Return_Exception()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = -10,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            Assert.Throws<ArgumentOutOfRangeException>(() => calculate.CalculatePrice(ticketRequest));
        }

        [Fact]
        public void CalculatePrice_AboveAgeLimit_Return_Exception()
        {
            var ticketRequest = new TicketRequest()
            {
                IsStudent = false,
                Age = 150,
                SessionTime = new TimeSpan(14, 0, 0),
                Day = DayOfWeek.Tuesday,
                IsVip = false
            };
            var calculate = new TicketPriceCalculator();
            Assert.Throws<ArgumentOutOfRangeException>(() => calculate.CalculatePrice(ticketRequest));
        }
    }
}