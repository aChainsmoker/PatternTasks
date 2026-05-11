using AbstractFactory.Concrete;
using AbstractFactory.Concrete.Factories.Economy;
using AbstractFactory.Concrete.Factories.Extra;
using AbstractFactory.Concrete.Factories.Standart;

var economyFactory = new EconomyFactory();
var economyCar = new Car(economyFactory);
economyCar.GetSpecification();

var standardFactory = new StandartFactory();
var standardCar = new Car(standardFactory);
standardCar.GetSpecification();

var extraFactory = new ExtraFactory();
var extraCar = new Car(extraFactory);
extraCar.GetSpecification();
