# PromptedTextBox Net10

A lightweight WinForms TextBox control that supports modern placeholder text.  
Instead of placing a label next to a field, the control displays a gray prompt inside the box itself.  
The prompt disappears the moment the user begins typing.

This brings WinForms up to the UI expectations of the last twenty years without hacks, overlays, or custom drawing.

## Features

- Compatible with .Net 10 projects
- Built‑in placeholder/prompt text  
- Prompt vanishes on first keystroke  
- Full support for standard TextBox events  
- Drop‑in replacement for the stock control  
- No dependencies, no configuration, no surprises
- Raises `LookupRequested` event when F7 is pressed

## Lookup Integration

If the user presses **F7** while the control has focus, the control raises the `LookupRequested` event.  
You can handle this event to display your own lookup window (for example, a list of vendors, accounts, or any other reference data).

This mirrors the behavior used throughout my applications for nearly forty years:  
F7 means “show me the list so I don’t have to remember the code.”

Example:

    Private Sub PromptedTextBox1_LookupRequested(...) Handles PromptedTextBox1.LookupRequested
        ShowVendorLookup()
    End Sub

## Why this control exists

Classic WinForms never added placeholder support, so developers resort to awkward workarounds.  
PromptedTextBox does the job properly, with predictable behavior and a clean API.  
It has been used for years in real applications and has proven stable and practical.

## Usage

1. Add the DLL to your project’s references.  
2. Drop a PromptedTextBox onto your form.  
3. Set the `Prompt` property to whatever label you want displayed.  

That’s all you need.

## Notes

Can only be used with the .Net 10 Windows platform.

## License

This control is released under a fully permissive license.  
Do something MIRACULOUS with it!
