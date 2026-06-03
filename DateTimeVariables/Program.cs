

using System.Globalization; // needed for CultureInfo.InvariantCulture

DateTime today = DateTime.Now;

//DateTime today = DateTime.UtcNow; // this will give us the current date and time in Coordinated Universal Time (UTC) instead of the local time zone. This can be useful for applications that need to work with dates and times across different time zones, as it provides a standard reference point.

//Console.WriteLine(today); // just prints the date and time in local time zone and format
//Console.WriteLine(today.ToString("t")); // putting .ToString("") gives us options to formate the date and time

//DateTime birthday = DateTime.Parse("20/04/1969"); // this will work on some systems but not on others, because the date format can be different based on the system's locale settings (e.g., MM/dd/yyyy in the US vs dd/MM/yyyy in many other countries)
DateTime birthday = DateTime.ParseExact("20/4/1969", "d/M/yyyy", CultureInfo.InvariantCulture); // this is a more specific way to parse a date string, where we provide the exact format of the date string and the culture info to ensure it is parsed correctly regardless of the system's locale settings

//Console.WriteLine(birthday.ToString());

Console.WriteLine(today.ToString("MMMM dd, yyyy hh:mm tt UTCzzz")); // this will print the date and time in a specific format: full month name, day, year, hour (12-hour format), minute, AM/PM designator, and the UTC offset. For example: "April 27, 2024 02:30 PM UTC+00:00". The "UTCzzz" part will show the time zone offset from UTC.