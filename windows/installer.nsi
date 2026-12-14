!include "MUI2.nsh"

Name "Khmer IME"
OutFile "KhmerIME-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\KhmerIME"
RequestExecutionLevel user

!define MUI_ICON "app.ico"
!define MUI_UNICON "app.ico"
!define MUI_ABORTWARNING

!define MUI_FINISHPAGE_RUN "$INSTDIR\KhmerIME.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Launch Khmer IME"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "English"

Section "Install"
    nsExec::ExecToLog 'taskkill /F /IM KhmerIME.exe'

    SetOutPath "$INSTDIR"
    File "KhmerIME.exe"
    File "app.ico"
    File "README.md"
    File /nonfatal "dict.json"

    CreateShortcut "$SMPROGRAMS\Khmer IME.lnk" "$INSTDIR\KhmerIME.exe" "" "$INSTDIR\app.ico"
    CreateShortcut "$DESKTOP\Khmer IME.lnk" "$INSTDIR\KhmerIME.exe" "" "$INSTDIR\app.ico"

    WriteUninstaller "$INSTDIR\Uninstall.exe"

    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\KhmerIME" "DisplayName" "Khmer IME"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\KhmerIME" "UninstallString" '"$INSTDIR\Uninstall.exe"'
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\KhmerIME" "DisplayIcon" "$INSTDIR\app.ico"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\KhmerIME" "Publisher" "NextOCR"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\KhmerIME" "DisplayVersion" "1.0.1"
SectionEnd

Section "Uninstall"
    nsExec::ExecToLog 'taskkill /F /IM KhmerIME.exe'

    Delete "$SMPROGRAMS\Khmer IME.lnk"
    Delete "$DESKTOP\Khmer IME.lnk"

    Delete "$INSTDIR\KhmerIME.exe"
    Delete "$INSTDIR\app.ico"
    Delete "$INSTDIR\README.md"
    Delete "$INSTDIR\dict.json"
    Delete "$INSTDIR\Uninstall.exe"
    RMDir "$INSTDIR"

    DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\KhmerIME"
    DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "KhmerIME"
SectionEnd
