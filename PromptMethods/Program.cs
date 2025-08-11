using PromptMethods.UI;

string fName, lName, status;
DateTime dob;
int age;


fName = Prompter.GetRequiredString("Enter your first name: ");
lName = Prompter.GetRequiredString("Enter your last name: ");
dob = Prompter.GetPastDate("Enter Date of Birth: ");
age = Prompter.GetIntInRange("Enter Age: ", 1, 120);
status = Prompter.GetMaritalStatus();

Printer.PrintHeader();
Printer.PrintAboutMe(fName, lName, dob, age, status);