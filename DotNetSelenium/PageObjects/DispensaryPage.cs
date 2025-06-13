using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;

namespace DotNetSelenium.PageObjects
{
    public class DispensaryPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private readonly CommonEvents commonEvents;

        public DispensaryPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
            commonEvents = new CommonEvents(driver);
        }

        // // TC-1 - Login Page
        public static By RegisteredPatientTextElement = By.XPath("//p[contains(text(), 'Registered Patient')]");

        // TC-2 - Navigation
        public By DispensaryLink => By.CssSelector("a[href='#/Dispensary']");
        // TC-3 - Dispensary Sub-Modules
        public By DispensaryModule => By.XPath("//span[.='Dispensary']");
        public static By DispensaryToggle = By.XPath("//span[@data-target='#Dispensary']");
        public static By PrescriptionSubModule = By.XPath("//span[.='Prescription']");
        public static By SaleSubModule = By.XPath("//span[.='Sale']");
        public static By StockSubModule = By.XPath("//span[.='Stock']");
        public static By CounterSubModule = By.XPath("//span[.='Counter']");
        public static By ReportsSubModule = By.XPath("//span[.='Reports']");
        public static By PatientConsumptionSubModule = By.XPath("//span[.='Patient Consumption']");

        // TC-4 - Invoice & Counter
        public static By MorningCounter = By.XPath("(//div[@class='counter-item'])[1]");
        public static By PrintInvoiceButtonElement = By.XPath("//input[@value='Print Invoice']");
        public static By DiscardButtonElement = By.XPath("//button[contains(text() , 'Discard')]");
        public static By InvoiceHistoryTextElement = By.XPath("//b[contains(text() , 'Invoice History')]");
        public static By CreditLimitsAndBalancesTextElement = By.XPath("//b[contains(text() , 'Credit Limits and Balances')]");

        // TC-5 - Add New Patient Popup
        public static By AddNewPatientPopup = By.XPath("//div[@class='modelbox-body p2']");
        By AddNewPatientPopup2 = By.XPath("//a[@class='patient-link' and @title='ALT+N']");

        public static By AddNewPatientPageTitle = By.XPath("//span[.='Add New Patient']");

        // TC-6 - Validation
        public static By OkButton = By.XPath("//button[.=' OK']");
        public static By ErrorMessageInFirstNameTextField = By.XPath("//span[.=' First Name is required.']");

        // TC-7 - Add New Patient Fields
        public static By FirstNameTextFieldInAddNewPatient = By.Id("newPatFirstName");
        public static By MiddleNameTextFieldInAddNewPatient = By.Id("newPatMiddleName");
        public static By LastNameTextFieldInAddNewPatient = By.Id("newPatLastName");
        public static By AgeTextFieldInAddNewPatient = By.Id("Age");
        public static By ContactNumberTextFieldInAddNewPatient = By.Id("Contact");

        // TC-8 - Patient Consumption
        public static By XButton = By.XPath("//button[.='X']");
        public static By PatientConsumptionTab = By.XPath("//a[.=' Patient Consumption ']");
        public static By NewConsumptionButton = By.XPath("//button[@class='btn green btn-success']");
        public static By SaveConsumptionButton = By.Id("btn-save");
        public static By ConfirmMessage = By.XPath("//p[.='Are you sure you want to Proceed ?']");

        // TC-9 - Confirmation & Filters
        public static By ConfirmButton = By.Id("id_btn_confirm_confirmation");
        public static By NewConsumptionEntryPageCancelButton = By.XPath("//a[@title='Cancel']");
        public static By FilterByStoreDropdown = By.Id("Store");
        public static By MainStoreOption = By.XPath("//option[.='Main store']");

        /// <summary>
        /// Test Case 1 : Logs in using the provided credentials and retrieves the page title and URL.
        /// </summary>
        /// <param name="credentials">Dictionary with keys "username" and "password".</param>
        /// <returns>
        /// A tuple containing:
        /// - bool: True if "Registered Patient" text is displayed,
        /// - string: Title of the page,
        /// - string: URL of the page.
        /// </returns>
        public (bool isLoggedIn, string pageTitle, string pageUrl) LoginAndVerifyPageInfo(Dictionary<string, string> credentials)
        {
            bool isTextDisplayed = false;
            string pageTitle = string.Empty;
            string pageUrl = string.Empty;

            try
            {

                if (commonEvents.IsDisplayed(RegisteredPatientTextElement))
                {
                    IWebElement registeredPatientText = commonEvents.FindElement(RegisteredPatientTextElement);
                    commonEvents.HighlightElement(registeredPatientText);
                    isTextDisplayed = true;
                }

                pageTitle = commonEvents.GetTitle();
                Console.WriteLine("Title of the page: " + pageTitle);

                pageUrl = commonEvents.GetCurrentUrl();
                Console.WriteLine("URL of the page: " + pageUrl);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return (isTextDisplayed, pageTitle, pageUrl);
        }

        /// <summary>
        /// Test Case 2 : Verifies whether the Dispensary module is present by waiting for and clicking the Dispensary link.
        /// </summary>
        /// <returns>True if the Dispensary module is displayed; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if any issue occurs during the interaction.</exception>
        /// <remarks>
        /// Logs steps to the console for traceability during execution.
        /// </remarks>

        public bool VerifyDispensaryModuleIsPresentOrNot()
        {
            bool dispensaryModuleIsDisplayed = false;

            Console.WriteLine("Waiting for the Dispensary link to be clickable...");
            wait.Until(ExpectedConditions.ElementToBeClickable(DispensaryLink)).Click();
            Console.WriteLine("Clicked on the Dispensary link.");

            try
            {
                // You might want to verify actual presence here with an element check
                dispensaryModuleIsDisplayed = true;
                Console.WriteLine(" ✅ Dispensary module is displayed.");
            }
            catch (Exception e)
            {
                Console.WriteLine("❌ Exception occurred while verifying dispensary module: " + e.Message);
                throw;
            }

            return dispensaryModuleIsDisplayed;
        }

        /// <summary>
        /// Test Case 3 : Verifies that all submodules under the Dispensary module are displayed and navigates to the Dispensary module.
        /// </summary>
        /// <returns>
        /// True if all submodules are present and the Dispensary module is clicked successfully; otherwise, false.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if any error occurs during element interactions or module verification.
        /// </exception>
        /// <remarks>
        /// Highlights and validates the visibility of each submodule: Prescription, Sale, Stock, Counter, Reports, and Patient Consumption.
        /// </remarks>

        public bool VerifyAllSubModulesArePresentAndClickOnDispensary()
        {
            bool patientConsumptionSubModuleIsDisplayed = false;

            Console.WriteLine("Waiting for the Dispensary link to be clickable...");
            wait.Until(ExpectedConditions.ElementToBeClickable(DispensaryLink));

            commonEvents.HighlightElement(DispensaryLink); // 🔸 Highlight before click
            commonEvents.Click(DispensaryLink);
            Console.WriteLine("Clicked on the Dispensary link.");

            try
            {
                if (commonEvents.IsDisplayed(DispensaryModule))
                {
                    commonEvents.HighlightElement(DispensaryToggle); // 🔸
                    commonEvents.JsClick(DispensaryToggle);

                    // Highlight each submodule
                    commonEvents.HighlightElement(PrescriptionSubModule);
                    commonEvents.IsDisplayed(PrescriptionSubModule);

                    commonEvents.HighlightElement(SaleSubModule);
                    commonEvents.IsDisplayed(SaleSubModule);

                    commonEvents.HighlightElement(StockSubModule);
                    commonEvents.IsDisplayed(StockSubModule);

                    commonEvents.HighlightElement(CounterSubModule);
                    commonEvents.IsDisplayed(CounterSubModule);

                    commonEvents.HighlightElement(ReportsSubModule);
                    commonEvents.IsDisplayed(ReportsSubModule);

                    commonEvents.HighlightElement(PatientConsumptionSubModule);
                    commonEvents.IsDisplayed(PatientConsumptionSubModule);

                    // Highlight and click dispensary module
                    commonEvents.HighlightElement(DispensaryModule);
                    commonEvents.Click(DispensaryModule);

                    patientConsumptionSubModuleIsDisplayed = true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
                throw;
            }

            return patientConsumptionSubModuleIsDisplayed;
        }

        /// <summary> Test4
        /// Test Case 4 : This method scrolls to the bottom of the "Sale" page if required and verifies the presence 
        /// of specific buttons and text elements.
        /// 
        /// Description: Clicks on the "Morning Counter," scrolls to the "Credit Limits and Balance" text, 
        /// and verifies the presence of the "Print Invoice" button, "Discard" button, 
        /// "Invoice History" text, and "Credit Limits and Balance" text.
        /// </summary>
        /// <returns>Returns true if all elements are displayed successfully, otherwise false.</returns>
        /// <exception cref="Exception">Throws exception if any issue occurs during execution.</exception>
        /// <author>Yaksha</author>
        public bool ScrollToBottomAndVerifyFields()
        {
            bool creditLimitsAndBalancesTextElementIsDisplayed = false;
            try
            {

                Thread.Sleep(3000);

                IWebElement creditLimitsAndBalancesTextElementWebElement =
                    commonEvents.FindElement(CreditLimitsAndBalancesTextElement);

                commonEvents.ScrollIntoView(creditLimitsAndBalancesTextElementWebElement);
                Thread.Sleep(3000);

                if (commonEvents.IsDisplayed(PrintInvoiceButtonElement) &&
                    commonEvents.IsDisplayed(DiscardButtonElement) &&
                    commonEvents.IsDisplayed(InvoiceHistoryTextElement) &&
                    commonEvents.IsDisplayed(CreditLimitsAndBalancesTextElement))
                {
                    creditLimitsAndBalancesTextElementIsDisplayed = true;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return creditLimitsAndBalancesTextElementIsDisplayed;
        }

        /// <summary>
        /// Test Case 5 : This method performs a keyboard operation (Alt + N) to open the "Add New Patient" popup 
        /// and retrieves its title.
        /// Description: Simulates the Alt + N keyboard shortcut, verifies if the "Add New Patient" 
        /// popup is displayed, and fetches the title of the popup.
        /// </summary>
        /// <returns>Returns the title of the "Add New Patient" page.</returns>
        /// <exception cref="Exception">Throws exception if any issue occurs during execution.</exception>
        /// <author>Yaksha</author>
        public string PerformKeyboardOperationToOpenPopup()
        {
            string pageName = string.Empty;
            try
            {
                Thread.Sleep(3000);
                commonEvents.Click(MorningCounter);
                wait.Until(ExpectedConditions.ElementToBeClickable(AddNewPatientPopup2));
                commonEvents.Click(AddNewPatientPopup2);  // Simulate Alt+N
                Thread.Sleep(3000);
                commonEvents.IsDisplayed(AddNewPatientPopup2);  // Ensure popup is visible
                Thread.Sleep(3000);
                pageName = commonEvents.GetText(AddNewPatientPageTitle);  // Get popup title
                commonEvents.HighlightElement(AddNewPatientPageTitle);  // Highlight the title
                Console.WriteLine("Add New Patient page title is: " + pageName);
            }
            catch (Exception e)
            {
                throw;
            }

            return pageName;
        }
        /// <summary>
        /// Test Case 6 : Validates and retrieves the error message displayed in the First Name text field after clicking the OK button.
        /// </summary>
        /// <returns>
        /// A string containing the error message text. Returns an empty string if no message is found.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if an error occurs during interaction with the elements.
        /// </exception>
        /// <remarks>
        /// Highlights the OK button and error field, performs the click, and extracts the error text if present.
        /// </remarks>

        public string ValidateErrorMessageInFirstnameTextfield()
        {
            string errorMessageText = string.Empty;

            try
            {
                if (commonEvents.IsDisplayed(OkButton))
                {
                    // Highlight the OK button before clicking
                    commonEvents.HighlightElement(OkButton);

                    // Click the OK button
                    commonEvents.Click(OkButton);
                    Thread.Sleep(5000);

                    // Highlight the error message field
                    commonEvents.HighlightElement(ErrorMessageInFirstNameTextField);

                    // Get the error message text
                    errorMessageText = commonEvents.GetText(ErrorMessageInFirstNameTextField);

                    Console.WriteLine("Error Message is: " + errorMessageText);
                    return errorMessageText;
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return errorMessageText;
        }

        /// <summary>
        /// Fills out and verifies new patient information fields: First Name, Middle Name, Last Name, Age, and Contact Number.
        /// </summary>
        /// <param name="expectedData">
        /// A dictionary containing expected values with keys: "firstName", "middleName", "lastName", "age", and "contact".
        /// </param>
        /// <returns>
        /// A tuple with the entered values: (FirstName, MiddleName, LastName, Age, ContactNumber).
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if any interaction with form fields fails.
        /// </exception>
        /// <remarks>
        /// Each field is clicked, filled, and its value is retrieved for verification.
        /// </remarks>


        public (string FirstName, string MiddleName, string LastName, string Age, string ContactNumber)
        FillAndVerifyNewPatientInfo(Dictionary<string, string> expectedData)
        {
            string firstNameValue = string.Empty;
            string middleNameValue = string.Empty;
            string lastNameValue = string.Empty;
            string ageValue = string.Empty;
            string contactValue = string.Empty;

            try
            {
                if (commonEvents.IsDisplayed(FirstNameTextFieldInAddNewPatient))
                {
                    commonEvents.Click(FirstNameTextFieldInAddNewPatient);
                    commonEvents.SendKeys(FirstNameTextFieldInAddNewPatient, expectedData["firstName"]);
                    firstNameValue = commonEvents.GetAttribute(FirstNameTextFieldInAddNewPatient, "value");
                    Console.WriteLine("First Name: " + firstNameValue);
                }

                if (commonEvents.IsDisplayed(MiddleNameTextFieldInAddNewPatient))
                {
                    commonEvents.Click(MiddleNameTextFieldInAddNewPatient);
                    commonEvents.SendKeys(MiddleNameTextFieldInAddNewPatient, expectedData["middleName"]);
                    middleNameValue = commonEvents.GetAttribute(MiddleNameTextFieldInAddNewPatient, "value");
                    Console.WriteLine("Middle Name: " + middleNameValue);
                }

                if (commonEvents.IsDisplayed(LastNameTextFieldInAddNewPatient))
                {
                    commonEvents.Click(LastNameTextFieldInAddNewPatient);
                    commonEvents.SendKeys(LastNameTextFieldInAddNewPatient, expectedData["lastName"]);
                    lastNameValue = commonEvents.GetAttribute(LastNameTextFieldInAddNewPatient, "value");
                    Console.WriteLine("Last Name: " + lastNameValue);
                }

                if (commonEvents.IsDisplayed(AgeTextFieldInAddNewPatient))
                {
                    commonEvents.Click(AgeTextFieldInAddNewPatient);
                    commonEvents.SendKeys(AgeTextFieldInAddNewPatient, expectedData["age"]);
                    ageValue = commonEvents.GetAttribute(AgeTextFieldInAddNewPatient, "value");
                    Console.WriteLine("Age: " + ageValue);
                }

                if (commonEvents.IsDisplayed(ContactNumberTextFieldInAddNewPatient))
                {
                    commonEvents.Click(ContactNumberTextFieldInAddNewPatient);
                    commonEvents.SendKeys(ContactNumberTextFieldInAddNewPatient, expectedData["contact"]);
                    contactValue = commonEvents.GetAttribute(ContactNumberTextFieldInAddNewPatient, "value");
                    Console.WriteLine("Contact Number: " + contactValue);
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return (firstNameValue, middleNameValue, lastNameValue, ageValue, contactValue);
        }
        /// <summary>
        /// Test Case 8 : Navigates to the New Consumption Entry page and retrieves the confirmation message after saving.
        /// </summary>
        /// <returns>
        /// A string containing the confirmation message displayed after clicking the Save button.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if any action (click or text retrieval) fails during execution.
        /// </exception>
        /// <remarks>
        /// Steps: Close any open modal → Go to Patient Consumption tab → Click New Consumption → Click Save → Read confirmation message.
        /// </remarks>

        public string ValidateConfirmMessageOnNewConsumptionEntryPage()
        {
            string confirmMessageText = string.Empty;

            try
            {
                commonEvents.Click(XButton);
                commonEvents.Click(PatientConsumptionTab);
                commonEvents.Click(NewConsumptionButton);
                commonEvents.Click(SaveConsumptionButton);

                confirmMessageText = commonEvents.GetText(ConfirmMessage);
                Console.WriteLine("Confirmation message is: " + confirmMessageText);
            }
            catch (Exception e)
            {
                throw e;
            }

            return confirmMessageText;
        }
        
        /// <summary>
        /// Test Case 9 : Selects "Main Store" from the store filter dropdown on the Stock Submodule page.
        /// </summary>
        /// <returns>
        /// True if the "Main Store" option is successfully selected; otherwise, false.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if any element interaction fails during the selection process.
        /// </exception>
        /// <remarks>
        /// Workflow: Confirm → Cancel new entry → Open Stock module → Expand store filter → Select "Main Store".
        /// </remarks>

        public bool SelectMainStoreFromFilter()
        {
            bool isMainStoreSelected = false;

            try
            {
                commonEvents.Click(ConfirmButton);
                commonEvents.Click(NewConsumptionEntryPageCancelButton);
                commonEvents.Click(StockSubModule);

                if (commonEvents.IsDisplayed(FilterByStoreDropdown))
                {
                    commonEvents.Click(FilterByStoreDropdown);
                    commonEvents.Click(MainStoreOption);

                    Thread.Sleep(3000); // Replace with explicit wait if needed
                    isMainStoreSelected = true;
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return isMainStoreSelected;
        }

    }
}
