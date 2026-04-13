# TINA_JEKE_POE_PART1 - Cybersecurity Awareness Chatbot

A C# console-based chatbot application that educates users on cybersecurity 
topics. Built as part of the PROG6221 Programming 2A Portfolio of Evidence.

## Project Structure

The project is split across multiple classes for clean code structure:


Program.cs: Entry point - orchestrates startup sequence |
playNow.cs: Plays the WAV voice greeting on startup |
Logo.cs: Renders the ASCII art logo from an image file |
prompt_user.cs: Handles user name input and welcome display |
chats.cs: Core chatbot logic - processes questions and returns responses |

## Features

Voice Greeting: plays `Soundd.wav` automatically on startup using `SoundPlayer`
ASCII Art Logo: converts `logo.jpg` to ASCII art using pixel brightness mapping
User Name Prompt: validates that the user enters a name before proceeding
-Cybersecurity Q&A- responds to questions on:
  - Password safety
  - Phishing awareness
  - Safe browsing and HTTPS
  - Malware and viruses
  - Firewalls
  - Two-factor authentication (2FA)
  - Privacy and social media
  - Online scams
- ✅ **Input Validation** - handles empty input and unrecognised queries gracefully
- 🎨 **Colour-coded Output** - different colours for chatbot vs user messages
- ⚙️ **CI/CD** - GitHub Actions workflow runs a .NET build check on every push

## How to Use

1. Clone the repository and open `soundPlayer.sln` in Visual Studio
2. Build and run the project
3. The voice greeting plays and ASCII logo renders automatically
4. Enter your name when prompted
5. Ask the chatbot anything about cybersecurity
6. Type `exit` to quit

## Example Questions

- "Tell me about passwords"
- "What is phishing?"
- "How do I browse safely?"
- "What is a firewall?"
- "What is 2FA?"
- "What's your purpose?"

## Technologies

- C# / .NET Framework
- `System.Media.SoundPlayer` for audio
- `System.Drawing.Bitmap` for ASCII art generation
- GitHub Actions for CI
