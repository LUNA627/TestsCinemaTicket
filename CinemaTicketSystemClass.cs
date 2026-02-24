using CinemaTicketSystem;
using Xunit;

namespace CinemaTicketSystemTests
{
    public class CinemaTicketPriceCalculatorTests
    {
        // Обычный билет без скидок
        [Fact]
        public void CalculatePrice_AdultNoDiscounts_ReturnsBasePrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 28,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(300, price);
        }

        // Бесплатный билет для ребенка до 6 лет (верхняя граница: 5 лет)
        [Fact]
        public void CalculatePrice_ChildUnder6_ReturnsZero()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 5,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(0, price);
        }

        // Детская скидка 40% (нижняя граница: 6 лет)
        [Fact]
        public void CalculatePrice_ChildAge6_ReturnsDiscountedPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 6,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(180, price);
        }

        // Детская скидка 40% (верхняя граница: 17 лет)
        [Fact]
        public void CalculatePrice_ChildAge17_ReturnsDiscountedPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 17,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(180, price);
        }

        // Студенческая скидка 20% (нижняя граница: 18 лет)
        [Fact]
        public void CalculatePrice_StudentAge18_ReturnsDiscountedPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 18,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(240, price);
        }

        // Студенческая скидка 20% (верхняя граница: 25 лет)
        [Fact]
        public void CalculatePrice_StudentAge25_ReturnsDiscountedPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 25,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(240, price);
        }

        // Обычный билет (нижняя граница: 26 лет)
        [Fact]
        public void CalculatePrice_Age26NotStudent_ReturnsBasePrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 26,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(300, price);
        }

        // Обычный билет (верхняя граница: 64 лет)
        [Fact]
        public void CalculatePrice_Age64NotPensioner_ReturnsBasePrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 64,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(300, price);
        }

        // Пенсионная скидка 50% (нижняя граница: 65 лет)
        [Fact]
        public void CalculatePrice_PensionerAge65_ReturnsDiscountedPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 65,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(150, price);
        }

        // Пенсионная скидка 50% (верхняя граница возраста: 120 лет)
        [Fact]
        public void CalculatePrice_MaxAge120_ReturnsDiscountedPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 120,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(150, price);
        }

        // Скидка в среду 30% 
        [Fact]
        public void CalculatePrice_Wednesday_ReturnsDiscountedPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 29,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(210, price);
        }

        // VIP наценка 100% к базовой цене
        [Fact]
        public void CalculatePrice_VipTicket_ReturnsDoublePrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 29,
                IsStudent = false,
                IsVip = true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(600, price);
        }

        // Студент (20% скидка) + VIP (наценка 100%)
        [Fact]
        public void CalculatePrice_StudentWithVip_ReturnsCorrectPrice()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 25,
                IsStudent = true,
                IsVip = true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(480, price);
        }

        // Максимальная скидка (Среда (30%) / Утро (15%))
        [Fact]
        public void CalculatePrice_WednesdayAndMorning_AppliesMaxDiscountOnly()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 29,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(11, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(210, price);
        }


        // Несколько скидок сразу (Студент + с утра + в среду)
        [Fact]
        public void CalculatePrice_MultipleDiscountConditions_AppliesMaxDiscountOnly()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 18,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(10, 0, 0)
            };

            var price = calculator.CalculatePrice(ticket);
            Assert.Equal(105, price);
        }


        // Проверка исключения при возрасте < 0
        [Fact]
        public void CalculatePrice_AgeLessThanZero_ThrowsArgumentOutOfRangeException()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = -1,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Sunday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.CalculatePrice(ticket));
        }

        // Проверка исключения при возрасте > 120
        [Fact]
        public void CalculatePrice_AgeGreaterThan120_ThrowsArgumentOutOfRangeException()
        {
            var calculator = new TicketPriceCalculator();
            var ticket = new TicketRequest
            {
                Age = 121,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Sunday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.CalculatePrice(ticket));
        }
    }
}