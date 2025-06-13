using System;
using NUnit.Framework;
using DotNetSelenium.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using CoreUtilities;
using DotNetSelenium.Listeners;
using DotNetSelenium.Utilities;
using Newtonsoft.Json.Linq;

namespace DotNetSelenium.TestCases
{
    [TestFixture]
    public class Tests : TestListener
    {

        private IWebDriver? driver;
        //private TestBase testBase;
        private LoginPage? loginPage;
        private AppointmentPage? appointmentPage;
        private DispensaryPage dispensaryPage;
        
    [OneTimeSetUp]
    public void OneTimeSetup()
        {
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://healthapp.yaksha.com/");
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);

            // Initialize the pages
            loginPage = new LoginPage(driver);
            appointmentPage = new AppointmentPage(driver);
            dispensaryPage = new DispensaryPage(driver);
            // Perform login
            loginPage.PerformLogin();
        }
        
        [Test,Order(1)]
        public void Test_LoginAndVerifyPageInfo_WithValidCredentials()
        {
            // Arrange: Prepare valid login credentials
            var credentials = new Dictionary<string, string>
            {
                { "username", "admin" },
                { "password", "pass@123" }
            };

            // Act: Perform login and verify page info
            var result = dispensaryPage.LoginAndVerifyPageInfo(credentials);

            // Assert: Validate expected results
            Assert.IsTrue(result.isLoggedIn, "Login failed or 'Registered Patient' text not found.");
            Assert.IsNotEmpty(result.pageTitle, "Page title should not be empty.");
            Assert.IsTrue(result.pageUrl.StartsWith("https://"), "Page URL is invalid.");

            Console.WriteLine($"Login: {result.isLoggedIn}, Title: {result.pageTitle}, URL: {result.pageUrl}");
        }

        [Test, Order(2)]
        public void VerifyDispensaryModuleIsPresentOrNot()
        {
            // Calling the method to verify if the Dispensary module is present
            bool dispensaryModuleIsDisplayed = dispensaryPage.VerifyDispensaryModuleIsPresentOrNot();
            if(!dispensaryModuleIsDisplayed)
            {
                Console.WriteLine("❌ Dispensary module is not displayed.");
            }
            else
            {
                Console.WriteLine("✅ Dispensary module is displayed.");
            }
            Assert.That(dispensaryModuleIsDisplayed, Is.True, "Dispensary module is not displayed.");
            
        }

        [Test,Order(3)]
        public void VerifyAllSubModulesArePresentAndClickOnDispensary()
        {
            // Calling the method to verify if the Dispensary module is present
            bool dispensarySubModuleAreDisplayed = dispensaryPage.VerifyAllSubModulesArePresentAndClickOnDispensary();
            if(!dispensarySubModuleAreDisplayed)
            {
                Console.WriteLine("❌ Dispensary sub-modules are not displayed.");
            }
            else
            {
                Console.WriteLine("✅ Dispensary sub-modules are displayed.");
            }
            Assert.That(dispensarySubModuleAreDisplayed, Is.True, "Dispensary module is not displayed.");
            
        }

        
        [Test, Order(4)]
        public void VerifyAddNewPatientPopupIsDisplayedAndTitleIsCorrect()
        {
                try
                {
                    string popupTitle = dispensaryPage.PerformKeyboardOperationToOpenPopup();

                    Assert.IsNotNull(popupTitle, "Popup title should not be null.");
                    Assert.IsNotEmpty(popupTitle, "Popup title should not be empty.");
                    Assert.AreEqual("Add New Patient", popupTitle.Trim(), "Popup title is incorrect.");
                }
                catch (Exception ex)
                {
                    Assert.Fail($"Test failed with exception: {ex.Message}");
                }
        }

        [Test, Order(5)]
        public void VerifyErrorMessageOnFirstNameField()
        {
            try
            {
                string actualErrorMessage = dispensaryPage.ValidateErrorMessageInFirstnameTextfield();

                // Log and verify the message
                Console.WriteLine("Actual error message: " + actualErrorMessage);

                Assert.IsNotNull(actualErrorMessage, "Error message should not be null.");
                Assert.IsNotEmpty(actualErrorMessage, "Error message should not be empty.");

                // Adjust this string to the exact expected message from your app
                string expectedErrorMessage = "First Name is required.";
                Assert.AreEqual(expectedErrorMessage, actualErrorMessage.Trim(), "Error message text is incorrect.");
            }
            catch (Exception ex)
            {
                Assert.Fail("Test failed due to exception: " + ex.Message);
            }
        }

        
    [Test,Order(7)]
        public void VerifyScrollAndFieldPresenceOnSalePage()
        {
            try
            {
                bool result = dispensaryPage.ScrollToBottomAndVerifyFields();
                Assert.IsTrue(result, "Expected elements were not found after scrolling.");
            }
            catch (Exception ex)
            {
                Assert.Fail($"Test failed due to exception: {ex.Message}");
            }
        }

    [Test,Order(6)]
    public void Test_FillAndVerifyNewPatientInfo()
    {
        // Arrange: Patient data input
        var inputData = new Dictionary<string, string>
        {
            { "firstName", "Alice" },
            { "middleName", "B" },
            { "lastName", "Carter" },
            { "age", "29" },
            { "contact", "9876543210" }
        };

        // Act: Fill the patient form and retrieve entered values
        var result = dispensaryPage.FillAndVerifyNewPatientInfo(inputData);

        // Assert: Verify each field was entered correctly
        Assert.AreEqual(inputData["firstName"], result.FirstName, "First Name mismatch");
        Assert.AreEqual(inputData["middleName"], result.MiddleName, "Middle Name mismatch");
        Assert.AreEqual(inputData["lastName"], result.LastName, "Last Name mismatch");
        Assert.AreEqual(inputData["age"], result.Age, "Age mismatch");
        Assert.AreEqual(inputData["contact"], result.ContactNumber, "Contact Number mismatch");

        Console.WriteLine("New Patient Info Verified Successfully:");
        Console.WriteLine($"Name: {result.FirstName} {result.MiddleName} {result.LastName}, Age: {result.Age}, Contact: {result.ContactNumber}");
    }

    [Test, Order(8)]
    public void Test_ConfirmMessageOnNewConsumptionEntryPage()
    {
        // Act: Trigger the confirm message
        string actualMessage = dispensaryPage.ValidateConfirmMessageOnNewConsumptionEntryPage();

        // Assert: Check the confirmation message
        string expectedMessage = "Are you sure you want to Proceed ?";
        Assert.AreEqual(expectedMessage, actualMessage, "The confirmation message did not match.");
        
        Console.WriteLine("Confirmation Message Verified: " + actualMessage);
    }

     [Test, Order(9)]
    public void Test_SelectMainStoreFromFilter()
    {
        bool result = dispensaryPage.SelectMainStoreFromFilter();
        Assert.IsTrue(result, "Failed to select 'Main store' from the dropdown.");
        Console.WriteLine("'Main store' selection successful.");
    }





        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                driver = null;
            }
        }


        /**
 * ------------------------------------------------------Helper Methods----------------------------------------------------
 */

        public void VerifyUserIsLoggedIn(IWebDriver driver)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//li[@class='dropdown dropdown-user']")));
            Assert.IsTrue(driver.FindElement(By.XPath("//li[@class='dropdown dropdown-user']")).Displayed);
        }

        public void VerifyUserIsLoggedOut(IWebDriver driver)
        {
            Assert.IsTrue(driver.FindElement(By.Id("login")).Displayed);
        }

        public void VerifyVisitType(IWebDriver driver)
        {
            var tableElements = driver.FindElements(By.CssSelector("div[col-id='AppointmentType']"));
            Assert.Greater(tableElements.Count, 1);
        }

        public void VerifyUserIsOnCorrectURL(IWebDriver driver, string expectedURL)
        {
            string actualURL = driver.Url;
            Assert.IsTrue(actualURL.Contains(expectedURL));
        }

        public void VerifyImageIsUploaded(IWebDriver driver)
        {
            Assert.IsTrue(driver.FindElement(By.CssSelector("div.wrapper img")).Displayed);
        }

        public void IsTooltipDisplayed(IWebDriver driver)
        {
            Assert.IsTrue(driver.FindElement(By.CssSelector("div.modal-content")).Displayed);
        }

        public void VerifyErrorMessage(IWebDriver driver)
        {
            Assert.IsTrue(driver.FindElement(By.XPath("//span[text()='Select doctor from the list.']")).Displayed);
        }

        public void OTBookingModalIsDisplayed(IWebDriver driver)
        {
            Assert.IsTrue(driver.FindElement(By.CssSelector("div.modelbox-div")).Displayed);
        }

        public void VerifyIfRecordsArePresent(IWebDriver driver)
        {
            var records = driver.FindElements(By.CssSelector("div[col-id='PatientName']"));
            Assert.Greater(records.Count, 1);
        }

        public void VerifyTdsTest(IWebDriver driver)
        {
            var patientNames = driver.FindElements(By.CssSelector("div[col-id='FullName']"));
            Assert.IsTrue(patientNames[1].Text.Contains("Rakesh"));
        }


    }
}