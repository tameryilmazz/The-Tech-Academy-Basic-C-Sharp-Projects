using System;

class DispatchEstimator
{
    static void Main()
    {
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Request the mass of the parcel
        Console.WriteLine("Please enter the package weight:");
        if (!double.TryParse(Console.ReadLine(), out double parcelMass))
        {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
            return;
        }

        if (parcelMass > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Ask for the side span of the parcel
        Console.WriteLine("Please enter the package width:");
        if (!double.TryParse(Console.ReadLine(), out double sideSpan))
        {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
            return;
        }

        // Ask for the elevation of the parcel
        Console.WriteLine("Please enter the package height:");
        if (!double.TryParse(Console.ReadLine(), out double elevation))
        {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
            return;
        }

        // Ask for the forward length of the parcel
        Console.WriteLine("Please enter the package length:");
        if (!double.TryParse(Console.ReadLine(), out double forwardLength))
        {
            Console.WriteLine("Invalid input. Please enter a numeric value.");
            return;
        }

        double totalSize = sideSpan + elevation + forwardLength;

        // Check if overall volume exceeds acceptable threshold
        if (totalSize > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Compute cost estimate based on dimensions and mass
        double shippingCost = (sideSpan * elevation * forwardLength * parcelMass) / 100;

        Console.WriteLine("Your estimated total for shipping this package is: ${0:0.00}", shippingCost);
        Console.WriteLine("Thank you!");
    }
}
