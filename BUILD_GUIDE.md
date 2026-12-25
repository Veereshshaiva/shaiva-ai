# Shaiva AI: build, setup and how it works
Keep the LICENSE file when you share it.

## How it works
Your voice → speech recognition → AI model (with the Shaiva rules) → tools (open apps, reminders, memory) → spoken reply.
With a Gemini key the AI runs online, so **no graphics card is needed**.

## Build (free, nothing to install for building)
1. Make an account at github.com and create a new repository.
2. Unzip Shaiva-source.zip. Using GitHub Desktop, copy everything inside the `Shaiva` folder (including hidden `.github`) into the repository, commit and push to GitHub.
3. Open the **Actions** tab and wait for "Build Shaiva installer".
4. Download the **Shaiva-Setup** result. It holds the installer .exe.
If the build shows red, copy the error text to me and I will fix it.

## Setup on a user's PC
1. Windows 10 (2004 or newer) or 11, 64-bit. Run the installer. It is unsigned, so Windows will warn; run only a file you built yourself.
2. Get a key at https://aistudio.google.com/apikey and paste it in Settings → AI. Each user should use their own key. Never put your key in the code.
3. Check the microphone, then press **Ctrl+Alt+V** and speak Kannada. Ctrl+Alt+Space types.
4. For slow PCs: Settings → turn start-up sequence off and reduce motion. Skip the offline AI.

## Test before giving it to people
Ask native speakers from Bengaluru, Mysuru, North Karnataka and the coast to try 20 daily sentences each. Note wrong words and add examples to `src/Shaiva.Core/Mind/Speak.cs`. Check that Kannada text displays correctly.

## Not done yet
- Nothing here has been compiled or run; GitHub's build is the first real test.
- Offline Kannada speech is not included. The offline voice speaks English and Hindi only.
- The "Shaiva" wake word is experimental. Use the keys if it doesn't respond.
- Menus are still in English. 
- Before selling, delete the unused eye drawing code (`marks`, `wheel` in `src/Shaiva.Spatial/Fx.hlsl`).
- No Android app. Most people use phones, so that is the next big step.

## 10 lakh+ daily conversations
You don't need to train a model to start; the online model already knows Kannada. Later:
1. Collect real conversations **only with clear consent**, with names and numbers removed.
2. Look at AI4Bharat's open Indian speech and translation resources, and check each licence.
3. Have native speakers review samples by district.
4. Fine-tune only after testing shows where the model fails.
With 10 lakh users you need a server, paid API or your own model hosting, limits and a privacy policy. Free keys have usage limits, and free-tier chats may be used by the provider, so tell users.
