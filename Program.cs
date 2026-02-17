using System;
using System.Collections.Generic;

namespace DesignPatterns
{
    // ============================================
    // CREATIONAL PATTERNS
    // ============================================

    // 1. SINGLETON - Ensures only one instance exists
    public class Singleton
    {
        private static Singleton _instance;
        private static readonly object _lock = new object();

        private Singleton() { }

        public static Singleton Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new Singleton();
                    return _instance;
                }
            }
        }

        public void DoSomething() => Console.WriteLine("Singleton instance doing work");
    }

    // 2. FACTORY METHOD - Creates objects without specifying exact class
    public abstract class Animal
    {
        public abstract string Speak();
    }

    public class Dog : Animal
    {
        public override string Speak() => "Woof!";
    }

    public class Cat : Animal
    {
        public override string Speak() => "Meow!";
    }

    public abstract class AnimalFactory
    {
        public abstract Animal CreateAnimal();
    }

    public class DogFactory : AnimalFactory
    {
        public override Animal CreateAnimal() => new Dog();
    }

    public class CatFactory : AnimalFactory
    {
        public override Animal CreateAnimal() => new Cat();
    }

    // 3. ABSTRACT FACTORY - Creates families of related objects
    public interface IButton
    {
        void Render();
    }

    public interface ICheckbox
    {
        void Render();
    }

    public class WindowsButton : IButton
    {
        public void Render() => Console.WriteLine("Rendering Windows button");
    }

    public class MacButton : IButton
    {
        public void Render() => Console.WriteLine("Rendering Mac button");
    }

    public class WindowsCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("Rendering Windows checkbox");
    }

    public class MacCheckbox : ICheckbox
    {
        public void Render() => Console.WriteLine("Rendering Mac checkbox");
    }

    public interface IGUIFactory
    {
        IButton CreateButton();
        ICheckbox CreateCheckbox();
    }

    public class WindowsFactory : IGUIFactory
    {
        public IButton CreateButton() => new WindowsButton();
        public ICheckbox CreateCheckbox() => new WindowsCheckbox();
    }

    public class MacFactory : IGUIFactory
    {
        public IButton CreateButton() => new MacButton();
        public ICheckbox CreateCheckbox() => new MacCheckbox();
    }

    // 4. BUILDER - Constructs complex objects step by step
    public class Pizza
    {
        public string Dough { get; set; }
        public string Sauce { get; set; }
        public string Topping { get; set; }

        public override string ToString() => $"Pizza with {Dough}, {Sauce}, {Topping}";
    }

    public class PizzaBuilder
    {
        private Pizza _pizza = new Pizza();

        public PizzaBuilder SetDough(string dough)
        {
            _pizza.Dough = dough;
            return this;
        }

        public PizzaBuilder SetSauce(string sauce)
        {
            _pizza.Sauce = sauce;
            return this;
        }

        public PizzaBuilder SetTopping(string topping)
        {
            _pizza.Topping = topping;
            return this;
        }

        public Pizza Build() => _pizza;
    }

    // 5. PROTOTYPE - Creates new objects by cloning existing ones
    public abstract class Shape
    {
        public int X { get; set; }
        public int Y { get; set; }

        public abstract Shape Clone();
    }

    public class Circle : Shape
    {
        public int Radius { get; set; }

        public override Shape Clone()
        {
            return new Circle { X = this.X, Y = this.Y, Radius = this.Radius };
        }
    }

    // ============================================
    // STRUCTURAL PATTERNS
    // ============================================

    // 6. ADAPTER - Makes incompatible interfaces work together
    public interface ITarget
    {
        string GetRequest();
    }

    public class Adaptee
    {
        public string GetSpecificRequest() => "Specific request from Adaptee";
    }

    public class Adapter : ITarget
    {
        private readonly Adaptee _adaptee;

        public Adapter(Adaptee adaptee)
        {
            _adaptee = adaptee;
        }

        public string GetRequest() => $"Adapter: {_adaptee.GetSpecificRequest()}";
    }

    // 7. BRIDGE - Separates abstraction from implementation
    public interface IDevice
    {
        void TurnOn();
        void TurnOff();
    }

    public class TV : IDevice
    {
        public void TurnOn() => Console.WriteLine("TV is ON");
        public void TurnOff() => Console.WriteLine("TV is OFF");
    }

    public class Radio : IDevice
    {
        public void TurnOn() => Console.WriteLine("Radio is ON");
        public void TurnOff() => Console.WriteLine("Radio is OFF");
    }

    public abstract class RemoteControl
    {
        protected IDevice device;

        protected RemoteControl(IDevice device)
        {
            this.device = device;
        }

        public abstract void PowerOn();
        public abstract void PowerOff();
    }

    public class BasicRemote : RemoteControl
    {
        public BasicRemote(IDevice device) : base(device) { }

        public override void PowerOn() => device.TurnOn();
        public override void PowerOff() => device.TurnOff();
    }

    // 8. COMPOSITE - Composes objects into tree structures
    public abstract class Component
    {
        public abstract void Operation();
    }

    public class Leaf : Component
    {
        private string _name;

        public Leaf(string name)
        {
            _name = name;
        }

        public override void Operation() => Console.WriteLine($"Leaf {_name}");
    }

    public class Composite : Component
    {
        private List<Component> _children = new List<Component>();

        public void Add(Component component) => _children.Add(component);
        public void Remove(Component component) => _children.Remove(component);

        public override void Operation()
        {
            Console.WriteLine("Composite operation:");
            foreach (var child in _children)
                child.Operation();
        }
    }

    // 9. DECORATOR - Adds responsibilities to objects dynamically
    public interface ICoffee
    {
        double GetCost();
        string GetDescription();
    }

    public class SimpleCoffee : ICoffee
    {
        public double GetCost() => 5.0;
        public string GetDescription() => "Simple coffee";
    }

    public abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee _coffee;

        public CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }

        public virtual double GetCost() => _coffee.GetCost();
        public virtual string GetDescription() => _coffee.GetDescription();
    }

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override double GetCost() => base.GetCost() + 1.5;
        public override string GetDescription() => base.GetDescription() + ", milk";
    }

    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override double GetCost() => base.GetCost() + 0.5;
        public override string GetDescription() => base.GetDescription() + ", sugar";
    }

    // 10. FACADE - Provides simplified interface to complex subsystem
    public class SubsystemA
    {
        public void OperationA() => Console.WriteLine("Subsystem A operation");
    }

    public class SubsystemB
    {
        public void OperationB() => Console.WriteLine("Subsystem B operation");
    }

    public class SubsystemC
    {
        public void OperationC() => Console.WriteLine("Subsystem C operation");
    }

    public class Facade
    {
        private SubsystemA _a = new SubsystemA();
        private SubsystemB _b = new SubsystemB();
        private SubsystemC _c = new SubsystemC();

        public void SimpleOperation()
        {
            _a.OperationA();
            _b.OperationB();
            _c.OperationC();
        }
    }

    // 11. FLYWEIGHT - Shares common state between multiple objects
    public class Flyweight
    {
        private string _sharedState;

        public Flyweight(string sharedState)
        {
            _sharedState = sharedState;
        }

        public void Operation(string uniqueState)
        {
            Console.WriteLine($"Flyweight: Shared ({_sharedState}) and unique ({uniqueState}) state");
        }
    }

    public class FlyweightFactory
    {
        private Dictionary<string, Flyweight> _flyweights = new Dictionary<string, Flyweight>();

        public Flyweight GetFlyweight(string key)
        {
            if (!_flyweights.ContainsKey(key))
            {
                _flyweights[key] = new Flyweight(key);
                Console.WriteLine($"Created new flyweight for key: {key}");
            }
            return _flyweights[key];
        }
    }

    // 12. PROXY - Provides placeholder for another object
    public interface ISubject
    {
        void Request();
    }

    public class RealSubject : ISubject
    {
        public void Request() => Console.WriteLine("RealSubject: Handling request");
    }

    public class ProxySubject : ISubject
    {
        private RealSubject _realSubject;

        public void Request()
        {
            if (_realSubject == null)
                _realSubject = new RealSubject();

            Console.WriteLine("Proxy: Logging before request");
            _realSubject.Request();
            Console.WriteLine("Proxy: Logging after request");
        }
    }

    // ============================================
    // BEHAVIORAL PATTERNS
    // ============================================

    // 13. CHAIN OF RESPONSIBILITY - Passes request along chain of handlers
    public abstract class Handler
    {
        protected Handler _nextHandler;

        public void SetNext(Handler handler)
        {
            _nextHandler = handler;
        }

        public abstract void HandleRequest(int request);
    }

    public class ConcreteHandler1 : Handler
    {
        public override void HandleRequest(int request)
        {
            if (request < 10)
                Console.WriteLine($"Handler1 handled request {request}");
            else if (_nextHandler != null)
                _nextHandler.HandleRequest(request);
        }
    }

    public class ConcreteHandler2 : Handler
    {
        public override void HandleRequest(int request)
        {
            if (request >= 10)
                Console.WriteLine($"Handler2 handled request {request}");
            else if (_nextHandler != null)
                _nextHandler.HandleRequest(request);
        }
    }

    // 14. COMMAND - Encapsulates request as an object
    public interface ICommand
    {
        void Execute();
    }

    public class Light
    {
        public void TurnOn() => Console.WriteLine("Light is ON");
        public void TurnOff() => Console.WriteLine("Light is OFF");
    }

    public class LightOnCommand : ICommand
    {
        private Light _light;

        public LightOnCommand(Light light)
        {
            _light = light;
        }

        public void Execute() => _light.TurnOn();
    }

    public class LightOffCommand : ICommand
    {
        private Light _light;

        public LightOffCommand(Light light)
        {
            _light = light;
        }

        public void Execute() => _light.TurnOff();
    }

    public class RemoteController
    {
        private ICommand _command;

        public void SetCommand(ICommand command)
        {
            _command = command;
        }

        public void PressButton()
        {
            _command.Execute();
        }
    }

    // 15. ITERATOR - Traverses elements without exposing underlying representation
    public interface IIterator<T>
    {
        T Next();
        bool HasNext();
    }

    public class ConcreteIterator<T> : IIterator<T>
    {
        private List<T> _collection;
        private int _position = 0;

        public ConcreteIterator(List<T> collection)
        {
            _collection = collection;
        }

        public bool HasNext() => _position < _collection.Count;

        public T Next()
        {
            if (HasNext())
                return _collection[_position++];
            return default(T);
        }
    }

    // 16. MEDIATOR - Reduces coupling between components
    public interface IMediator
    {
        void Notify(object sender, string ev);
    }

    public class ConcreteMediator : IMediator
    {
        private Component1 _component1;
        private Component2 _component2;

        public ConcreteMediator(Component1 component1, Component2 component2)
        {
            _component1 = component1;
            _component1.SetMediator(this);
            _component2 = component2;
            _component2.SetMediator(this);
        }

        public void Notify(object sender, string ev)
        {
            if (ev == "A")
            {
                Console.WriteLine("Mediator reacts to A and triggers:");
                _component2.DoC();
            }
            if (ev == "D")
            {
                Console.WriteLine("Mediator reacts to D and triggers:");
                _component1.DoB();
            }
        }
    }

    public class BaseComponent
    {
        protected IMediator _mediator;

        public void SetMediator(IMediator mediator)
        {
            _mediator = mediator;
        }
    }

    public class Component1 : BaseComponent
    {
        public void DoA()
        {
            Console.WriteLine("Component1 does A");
            _mediator.Notify(this, "A");
        }

        public void DoB()
        {
            Console.WriteLine("Component1 does B");
        }
    }

    public class Component2 : BaseComponent
    {
        public void DoC()
        {
            Console.WriteLine("Component2 does C");
        }

        public void DoD()
        {
            Console.WriteLine("Component2 does D");
            _mediator.Notify(this, "D");
        }
    }

    // 17. MEMENTO - Saves and restores object state
    public class Memento
    {
        public string State { get; private set; }

        public Memento(string state)
        {
            State = state;
        }
    }

    public class Originator
    {
        private string _state;

        public void SetState(string state)
        {
            _state = state;
            Console.WriteLine($"State set to: {_state}");
        }

        public Memento SaveToMemento()
        {
            return new Memento(_state);
        }

        public void RestoreFromMemento(Memento memento)
        {
            _state = memento.State;
            Console.WriteLine($"State restored to: {_state}");
        }
    }

    public class Caretaker
    {
        private List<Memento> _mementos = new List<Memento>();

        public void Add(Memento memento)
        {
            _mementos.Add(memento);
        }

        public Memento Get(int index)
        {
            return _mementos[index];
        }
    }

    // 18. OBSERVER - Notifies multiple objects about state changes
    public interface IObserver
    {
        void Update(string message);
    }

    public class ConcreteObserver : IObserver
    {
        private string _name;

        public ConcreteObserver(string name)
        {
            _name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"{_name} received: {message}");
        }
    }

    public class Subject
    {
        private List<IObserver> _observers = new List<IObserver>();

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify(string message)
        {
            foreach (var observer in _observers)
                observer.Update(message);
        }
    }

    // 19. STATE - Alters behavior when internal state changes
    public interface IState
    {
        void Handle(Context context);
    }

    public class ConcreteStateA : IState
    {
        public void Handle(Context context)
        {
            Console.WriteLine("State A handling");
            context.State = new ConcreteStateB();
        }
    }

    public class ConcreteStateB : IState
    {
        public void Handle(Context context)
        {
            Console.WriteLine("State B handling");
            context.State = new ConcreteStateA();
        }
    }

    public class Context
    {
        public IState State { get; set; }

        public Context(IState state)
        {
            State = state;
        }

        public void Request()
        {
            State.Handle(this);
        }
    }

    // 20. STRATEGY - Defines family of algorithms and makes them interchangeable
    public interface IStrategy
    {
        int Execute(int a, int b);
    }

    public class AddStrategy : IStrategy
    {
        public int Execute(int a, int b) => a + b;
    }

    public class SubtractStrategy : IStrategy
    {
        public int Execute(int a, int b) => a - b;
    }

    public class MultiplyStrategy : IStrategy
    {
        public int Execute(int a, int b) => a * b;
    }

    public class StrategyContext
    {
        private IStrategy _strategy;

        public void SetStrategy(IStrategy strategy)
        {
            _strategy = strategy;
        }

        public int ExecuteStrategy(int a, int b)
        {
            return _strategy.Execute(a, b);
        }
    }

    // 21. TEMPLATE METHOD - Defines skeleton of algorithm in base class
    public abstract class DataProcessor
    {
        public void Process()
        {
            ReadData();
            ProcessData();
            SaveData();
        }

        protected abstract void ReadData();
        protected abstract void ProcessData();

        protected void SaveData()
        {
            Console.WriteLine("Saving data (default implementation)");
        }
    }

    public class CSVDataProcessor : DataProcessor
    {
        protected override void ReadData()
        {
            Console.WriteLine("Reading CSV data");
        }

        protected override void ProcessData()
        {
            Console.WriteLine("Processing CSV data");
        }
    }

    public class XMLDataProcessor : DataProcessor
    {
        protected override void ReadData()
        {
            Console.WriteLine("Reading XML data");
        }

        protected override void ProcessData()
        {
            Console.WriteLine("Processing XML data");
        }
    }

    // 22. VISITOR - Separates algorithms from objects they operate on
    public interface IVisitor
    {
        void Visit(ElementA element);
        void Visit(ElementB element);
    }

    public interface IElement
    {
        void Accept(IVisitor visitor);
    }

    public class ElementA : IElement
    {
        public void Accept(IVisitor visitor)
        {
            visitor.Visit(this);
        }

        public string OperationA() => "ElementA";
    }

    public class ElementB : IElement
    {
        public void Accept(IVisitor visitor)
        {
            visitor.Visit(this);
        }

        public string OperationB() => "ElementB";
    }

    public class ConcreteVisitor : IVisitor
    {
        public void Visit(ElementA element)
        {
            Console.WriteLine($"Visitor processes {element.OperationA()}");
        }

        public void Visit(ElementB element)
        {
            Console.WriteLine($"Visitor processes {element.OperationB()}");
        }
    }

    // ============================================
    // USAGE EXAMPLES
    // ============================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CREATIONAL PATTERNS ===\n");

            // Singleton
            Console.WriteLine("1. Singleton:");
            var singleton = Singleton.Instance;
            singleton.DoSomething();

            // Factory Method
            Console.WriteLine("\n2. Factory Method:");
            AnimalFactory factory = new DogFactory();
            Animal animal = factory.CreateAnimal();
            Console.WriteLine(animal.Speak());

            AnimalFactory catFactory = new CatFactory();
            Animal cat = catFactory.CreateAnimal();
            Console.WriteLine(cat.Speak());

            // Abstract Factory
            Console.WriteLine("\n3. Abstract Factory:");
            IGUIFactory guiFactory = new WindowsFactory();
            var button = guiFactory.CreateButton();
            button.Render();

            // Builder
            Console.WriteLine("\n4. Builder:");
            var pizza = new PizzaBuilder()
                .SetDough("thin crust")
                .SetSauce("tomato")
                .SetTopping("pepperoni")
                .Build();
            Console.WriteLine(pizza);

            // Prototype
            Console.WriteLine("\n5. Prototype:");
            var circle1 = new Circle { X = 10, Y = 20, Radius = 5 };
            var circle2 = (Circle)circle1.Clone();
            Console.WriteLine($"Cloned circle: X={circle2.X}, Y={circle2.Y}, Radius={circle2.Radius}");

            Console.WriteLine("\n=== STRUCTURAL PATTERNS ===\n");

            // Adapter
            Console.WriteLine("6. Adapter:");
            var adaptee = new Adaptee();
            ITarget target = new Adapter(adaptee);
            Console.WriteLine(target.GetRequest());

            // Bridge
            Console.WriteLine("\n7. Bridge:");
            IDevice tv = new TV();
            RemoteControl remote = new BasicRemote(tv);
            remote.PowerOn();

            // Composite
            Console.WriteLine("\n8. Composite:");
            var tree = new Composite();
            tree.Add(new Leaf("Leaf A"));
            tree.Add(new Leaf("Leaf B"));
            tree.Operation();

            // Decorator
            Console.WriteLine("\n9. Decorator:");
            ICoffee coffee = new SimpleCoffee();
            coffee = new MilkDecorator(coffee);
            coffee = new SugarDecorator(coffee);
            Console.WriteLine($"{coffee.GetDescription()} costs ${coffee.GetCost()}");

            // Facade
            Console.WriteLine("\n10. Facade:");
            var facade = new Facade();
            facade.SimpleOperation();

            // Flyweight
            Console.WriteLine("\n11. Flyweight:");
            var flyweightFactory = new FlyweightFactory();
            var fw1 = flyweightFactory.GetFlyweight("shared1");
            fw1.Operation("unique1");
            var fw2 = flyweightFactory.GetFlyweight("shared1");
            fw2.Operation("unique2");

            // Proxy
            Console.WriteLine("\n12. Proxy:");
            ISubject proxy = new ProxySubject();
            proxy.Request();

            Console.WriteLine("\n=== BEHAVIORAL PATTERNS ===\n");

            // Chain of Responsibility
            Console.WriteLine("13. Chain of Responsibility:");
            var handler1 = new ConcreteHandler1();
            var handler2 = new ConcreteHandler2();
            handler1.SetNext(handler2);
            handler1.HandleRequest(5);
            handler1.HandleRequest(15);

            // Command
            Console.WriteLine("\n14. Command:");
            var light = new Light();
            var controller = new RemoteController();
            controller.SetCommand(new LightOnCommand(light));
            controller.PressButton();
            controller.SetCommand(new LightOffCommand(light));
            controller.PressButton();

            // Iterator
            Console.WriteLine("\n15. Iterator:");
            var list = new List<string> { "A", "B", "C" };
            var iterator = new ConcreteIterator<string>(list);
            while (iterator.HasNext())
                Console.WriteLine(iterator.Next());

            // Mediator
            Console.WriteLine("\n16. Mediator:");
            var c1 = new Component1();
            var c2 = new Component2();
            new ConcreteMediator(c1, c2);
            c1.DoA();

            // Memento
            Console.WriteLine("\n17. Memento:");
            var originator = new Originator();
            var caretaker = new Caretaker();
            originator.SetState("State1");
            caretaker.Add(originator.SaveToMemento());
            originator.SetState("State2");
            originator.RestoreFromMemento(caretaker.Get(0));

            // Observer
            Console.WriteLine("\n18. Observer:");
            var subject = new Subject();
            subject.Attach(new ConcreteObserver("Observer1"));
            subject.Attach(new ConcreteObserver("Observer2"));
            subject.Notify("Event occurred!");

            // State
            Console.WriteLine("\n19. State:");
            var context = new Context(new ConcreteStateA());
            context.Request();
            context.Request();

            // Strategy
            Console.WriteLine("\n20. Strategy:");
            var strategyContext = new StrategyContext();
            strategyContext.SetStrategy(new AddStrategy());
            Console.WriteLine($"10 + 5 = {strategyContext.ExecuteStrategy(10, 5)}");
            strategyContext.SetStrategy(new MultiplyStrategy());
            Console.WriteLine($"10 * 5 = {strategyContext.ExecuteStrategy(10, 5)}");

            // Template Method
            Console.WriteLine("\n21. Template Method:");
            DataProcessor processor = new CSVDataProcessor();
            processor.Process();

            // Visitor
            Console.WriteLine("\n22. Visitor:");
            var elements = new List<IElement> { new ElementA(), new ElementB() };
            var visitor = new ConcreteVisitor();
            foreach (var element in elements)
                element.Accept(visitor);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}