# Count Digit In Number

A simple .NET console application that counts the number of digits in a given integer.

## Features

- Takes an integer input from the user
- Counts the total number of digits in the number
- Handles negative numbers correctly by using absolute value

## Requirements

- .NET 10.0 or later

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) installed on your machine

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/CountDigitInNumber.git
   cd CountDigitInNumber
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

## Usage

When you run the application, it will prompt you to enter a number:

```
Enter a number to count the digit
12345
The number of digits in 12345 is: 5
```

The application will:
1. Accept any integer input (positive, negative, or zero)
2. Calculate the number of digits in the absolute value of the number
3. Display the count

## Examples

- Input: `123` → Output: `3`
- Input: `-456` → Output: `3`
- Input: `0` → Output: `0`
- Input: `9876543210` → Output: `10`

## How It Works

The `CountDigits` method:
1. Takes the absolute value of the input number to handle negative numbers
2. Uses a while loop to divide the number by 10 repeatedly
3. Increments a counter with each iteration until the number becomes 0
4. Returns the total count of digits

## Project Structure

- `Program.cs` - Main application file containing the entry point and digit counting logic
- `CountDigitInNumber.csproj` - Project file with .NET 10 configuration

## License

This project is open source and available under the [MIT License](LICENSE).

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Author

Your Name - [GitHub Profile](https://github.com/yourusername)

---

*Created as a learning project for counting digits in integers using C#*
