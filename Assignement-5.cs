using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

//
// ================== SINGLETON ==================
//
public sealed class ConfigurationManager
{
    private static readonly object _lock = new object();
    private static ConfigurationManager _instance;

    private Dictionary<string, string> settings;

    private ConfigurationManager()
    {
        settings = new Dictionary<string, string>();
    }

    public static ConfigurationManager GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new ConfigurationManager();
                }
            }
        }
        return _instance;
    }

    public void SetSetting(string key, string value)
    {
        settings[key] = value;
    }

    public string GetSetting(string key)
    {
        return settings.ContainsKey(key) ? settings[key] : "Not Found";
    }

    public void SaveToFile(string path)
    {
        using (StreamWriter writer = new StreamWriter(path))
        {
            foreach (var kvp in settings)
            {
                writer.WriteLine($"{kvp.Key}={kvp.Value}");
            }
        }
    }

    public void LoadFromFile(string path)
    {
        if (!File.Exists(path)) return;
        foreach (var line in File.ReadAllLines(path))
        {
            var parts = line.Split('=');
            if (parts.Length == 2)
            {
                settings[parts[0]] = parts[1];
            }
        }
    }
}

//
// ================== BUILDER ==================
//
public class Report
{
    public string Header { get; set; }
    public string Content { get; set; }
    public string Footer { get; set; }

    public void Display()
    {
        Console.WriteLine(Header);
        Console.WriteLine(Content);
        Console.WriteLine(Footer);
    }
}

public interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    Report GetReport();
}

public class TextReportBuilder : IReportBuilder
{
    private Report report = new Report();

    public void SetHeader(string header) { report.Header = "TEXT HEADER: " + header; }
    public void SetContent(string content) { report.Content = "TEXT CONTENT: " + content; }
    public void SetFooter(string footer) { report.Footer = "TEXT FOOTER: " + footer; }
    public Report GetReport() => report;
}

public class HtmlReportBuilder : IReportBuilder
{
    private Report report = new Report();

    public void SetHeader(string header) { report.Header = $"<h1>{header}</h1>"; }
    public void SetContent(string content) { report.Content = $"<p>{content}</p>"; }
    public void SetFooter(string footer) { report.Footer = $"<footer>{footer}</footer>"; }
    public Report GetReport() => report;
}

public class ReportDirector
{
    public Report ConstructReport(IReportBuilder builder, string header, string content, string footer)
    {
        builder.SetHeader(header);
        builder.SetContent(content);
        builder.SetFooter(footer);
        return builder.GetReport();
    }
}

//
// ================== PROTOTYPE ==================
//
public class Product : ICloneable
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public object Clone()
    {
        return new Product { Name = this.Name, Price = this.Price, Quantity = this.Quantity };
    }
}

public class Discount : ICloneable
{
    public string Code { get; set; }
    public double Percentage { get; set; }

    public object Clone()
    {
        return new Discount { Code = this.Code, Percentage = this.Percentage };
    }
}

public class Order : ICloneable
{
    public List<Product> Products { get; set; } = new List<Product>();
    public double DeliveryCost { get; set; }
    public Discount Discount { get; set; }
    public string PaymentMethod { get; set; }

    public object Clone()
    {
        Order clone = new Order
        {
            DeliveryCost = this.DeliveryCost,
            Discount = (Discount)this.Discount?.Clone(),
            PaymentMethod = this.PaymentMethod
        };

        foreach (var product in Products)
        {
            clone.Products.Add((Product)product.Clone());
        }

        return clone;
    }

    public void Display()
    {
        Console.WriteLine($"Payment: {PaymentMethod}, Delivery: {DeliveryCost}, Discount: {Discount?.Code ?? "None"}");
        foreach (var p in Products)
        {
            Console.WriteLine($"{p.Name} x {p.Quantity} = {p.Price * p.Quantity}");
        }
    }
}

//
// ================== MAIN DEMO ==================
//
public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== SINGLETON DEMO ===");
        var config1 = ConfigurationManager.GetInstance();
        config1.SetSetting("Theme", "Dark");
        config1.SetSetting("Language", "English");

        var config2 = ConfigurationManager.GetInstance();
        Console.WriteLine("Config2 Theme: " + config2.GetSetting("Theme")); // should print "Dark"
        Console.WriteLine();

        Console.WriteLine("=== BUILDER DEMO ===");
        ReportDirector director = new ReportDirector();

        IReportBuilder textBuilder = new TextReportBuilder();
        Report textReport = director.ConstructReport(textBuilder, "Text Report", "This is plain text", "End of Report");
        textReport.Display();
        Console.WriteLine();

        IReportBuilder htmlBuilder = new HtmlReportBuilder();
        Report htmlReport = director.ConstructReport(htmlBuilder, "HTML Report", "This is in HTML format", "Footer content");
        htmlReport.Display();
        Console.WriteLine();

        Console.WriteLine("=== PROTOTYPE DEMO ===");
        Order order1 = new Order
        {
            PaymentMethod = "Credit Card",
            DeliveryCost = 15,
            Discount = new Discount { Code = "SALE10", Percentage = 10 }
        };
        order1.Products.Add(new Product { Name = "Laptop", Price = 1000, Quantity = 1 });
        order1.Products.Add(new Product { Name = "Mouse", Price = 50, Quantity = 2 });

        Console.WriteLine("Original Order:");
        order1.Display();

        Order order2 = (Order)order1.Clone();
        order2.PaymentMethod = "PayPal";
        order2.Products[0].Quantity = 2; // change laptop quantity in clone

        Console.WriteLine("\nCloned Order:");
        order2.Display();
    }
}
