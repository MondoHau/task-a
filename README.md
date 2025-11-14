# Mystic Waves

A C# console application that calculates the total magical energy from alternating positive and negative energy waves.

## Description

This program simulates a mage named Nia who casts spells producing sequences of energy waves. The waves alternate between positive energy (`x`) and negative energy (`-x`), starting with positive energy.

## Features

- **Multiple Test Cases**: Process multiple test cases in one session
- **Input Validation**: Validate all user inputs with helpful error messages
- **Cancel Functionality**: Cancel current test sequence at any time with 'c' command
- **Quit Option**: Exit the program completely with 'q' command
- **Results Summary**: Display comprehensive summary of all completed test cases
- **User-Friendly Interface**: Clear prompts and formatted output

## How It Works

For each test case:
1. Enter energy value `x` (positive integer)
2. Enter number of waves `n` (integer between 0-10)
3. The program calculates total energy using the sequence: `x, -x, x, -x, ...`

### Calculation Formula
- If `n` is even: Total energy = 0 (pairs cancel out)
- If `n` is odd: Total energy = `x` (one positive energy remains)

## Usage

### Commands
- `q` - Quit the program completely
- `c` - Cancel current test sequence and show results
- `Enter` - Continue to next test or start new session

### Input Requirements
- **Test cases (t)**: Integer between 1-100
- **Energy value (x)**: Integer ≥ 1
- **Wave count (n)**: Integer between 0-10


## Running in Visual Studio

### Step-by-Step Instructions:

1. **Open Visual Studio**
   - Launch Visual Studio

2. **Open Existing Project**
   - Click "Open a project or solution"
   - Navigate to your project directory
   - Select the file named `task-a.sln`
   - Click "Open"

3. **Run the Program**
   - Press `Ctrl + F5` to run without debugging
   - Or press `F5` to run with debugging

### If `task-a.sln` doesn't exist:
- If you only have `Program.cs` file:
  1. Create new Console App project in Visual Studio
  2. Name it `task-a`
  3. Replace the default code in `Program.cs` with our code
  4. Save and run

## Program Structure

- **Main Loop**: Handles multiple test sessions
- **Input Validation**: Ensures all inputs meet requirements
- **Energy Calculation**: Computes total energy using alternating sequence
- **Results Management**: Stores and displays test case results
- **Cancellation System**: Allows mid-session cancellation

## Error Handling

- Invalid integer inputs
- Out-of-range values
- Empty inputs
- Proper handling of quit and cancel commands

## Requirements

- Visual Studio 2019 or later
- .NET Framework (included with Visual Studio)

## License

This project is for educational purposes.