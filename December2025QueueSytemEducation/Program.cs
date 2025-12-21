// See https://aka.ms/new-console-template for more information
using December2025QueueSytemEducation.SampleExample;
using December2025QueueSytemEducation.SampleExample.ObserverDesignPattern;

Console.WriteLine("Hello, World!");


UserSubject userSubject = new UserSubject();

userSubject.RegisterObserver(new EmailService());
userSubject.RegisterObserver(new SmsService());
userSubject.RegisterObserver(new DiscountService());



UserService userService = new UserService(new UserRepository(), userSubject);


userService.RegisterUser(new User { Id = 1, Email = "ahmet@outlook.com", PhoneNumber = "555 555 55 55" });


