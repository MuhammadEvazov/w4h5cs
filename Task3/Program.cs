using Task3;

var gauge = new Gaug();

gauge.value = 3;

gauge.Enhance();
gauge.Enhance();

gauge.Decrease();
gauge.Enhance();

Console.WriteLine(gauge.Full());