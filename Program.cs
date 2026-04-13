using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

class Program
{
    static void Main()
    {
        // Launch browser
        IWebDriver driver = new ChromeDriver();

        // Open website
        driver.Navigate().GoToUrl("https://www.google.com");

        // Print page title
        Console.WriteLine("Page Title: " + driver.Title);
        IWebElement searchBox = driver.FindElement(By.Name("q"));
        searchBox.SendKeys("Selenium C#");
        searchBox.SendKeys(Keys.Enter);

        // Close browser
        driver.Quit();
    }
}