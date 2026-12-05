// Copyright 2026, Patrice CHARBONNEAU
//                 a.k.a. Sigma3Wolf
//                 oIId: v2.00/2032/160e0e6a3176a8c4235332aa8e0d422c
//                 All rights reserved.
//                 https://b13.ca/
//
// This source code is licensed under the [BSD 3-Clause "New" or "Revised" License] found
// in the LICENSE file in the root directory of this source tree.

#region Usage and dependency
//*************************************************************************************************//
//** WARNING: If you modify this file, you MUST rename it to exclude the version number :WARNING **//
//*************************************************************************************************//
//      Usage:  Usefull functions for any Windows Form program.
// Dependency:  AppExPath
#endregion Usage and dependency

#region History
//    History:
// v4.00 - 2026-01-16:	Now using AppExPath;
// v4.01 - 2026-03-26:	Licence update;
// v4.02 - 2026-03-27:	Namespace update;
// v4.03 - 2026-12-05:	Adding Suffix to GetTitleName/SetTitleName;
#endregion History

#region b13 namespace
#pragma warning disable IDE0130
namespace b13;
#pragma warning restore IDE0130
#endregion b13 namespace

internal static partial class AppEx {
    //Constructor
    static AppEx() {
        //
    }

    //Usage: AppEx.SetTitleName(this);
    internal static void SetTitleName(this Form pobjForm, string pstrSuffix = "", bool pblnFullVersion = true, bool pblnKeepFormTitle = false) {
        string strRet = GetTitleName(pobjForm, pstrSuffix, pblnFullVersion, pblnKeepFormTitle);
        if (pobjForm != null) {
            pobjForm.Text = strRet;
        }
    }

    //Usage: string strRet = AppEx.GetTitleName(this);
    internal static string GetTitleName(this Form pobjForm, string pstrSuffix = "", bool pblnFullVersion = true, bool pblnKeepFormTitle = false) {
        string strTitle = "";
        string strVersion = Version(pblnFullVersion);

        if (pblnKeepFormTitle == false) {
            //Project/Properties/Package/General(go up from Licence, it's faster)/Assembly version x.y.z.r
            //Assembly objAssembly = Assembly.GetExecutingAssembly();
            System.Reflection.Assembly objAssembly = typeof(AppEx).Assembly;
            System.Reflection.AssemblyName objAssemblyName = objAssembly.GetName();
            if (objAssemblyName.Name != null) {
                strTitle = objAssemblyName.Name;
            }
        } else if (pobjForm != null) {
            strTitle = (pobjForm.Text ?? "").Trim();
        }

        if (strTitle.Length > 0) {
            strTitle = strTitle + " ";
        }

        string strRet = strTitle + strVersion + pstrSuffix;
        return strRet;
    }

    //Usage ex.: this.Text = AppEx.Version(this.Text);
    internal static string Version(bool pblnFullVersion = false, string pstrPrefix = "v") {
        string strVersion = "1.0.x";
        string strPrefix = pstrPrefix;

        //Add this in .csproj:
        //<PropertyGroup>
        //  <Version>1.0.1.4</Version>
        //</PropertyGroup>

        //Assembly objAssembly = Assembly.GetExecutingAssembly();
        System.Reflection.Assembly objAssembly = typeof(AppEx).Assembly;
        System.Reflection.AssemblyName objAssemblyName = objAssembly.GetName();
        if (objAssemblyName != null) {
            //Assembly version is in /Project/Properties/Package/General (Scroll way down)
            //Assembly version is in /Project/Properties/Package/Licence (Scroll a little bit up) <-- faster
            //Look for [Assembly Version] the value will then be stored in the [.csproj] file
            var version = objAssemblyName.Version;
            if (version != null) {
                strVersion = version.Major + "." + version.Minor + "." + version.Build;
                if (pblnFullVersion) {
                    strVersion = strVersion + " rev." + version.Revision;
                }
            }
        }

        strVersion = strPrefix + strVersion;
        return (strVersion);
    }

    internal static DialogResult MessageBoxEx(string pstrMessage, string pstrCaption = "Message", MessageBoxButtons penmMessageBoxButtons = MessageBoxButtons.OK, MessageBoxIcon pobjMessageBoxIcon = MessageBoxIcon.Information, MessageBoxDefaultButton pcntDefaultButton = MessageBoxDefaultButton.Button1) {
        DialogResult ReturnValue = MessageBox.Show(pstrMessage, pstrCaption, penmMessageBoxButtons, pobjMessageBoxIcon, pcntDefaultButton);

        return ReturnValue;
    }

    internal static void Sleep(int plngLength) {
        Thread.Sleep(plngLength);
        Application.DoEvents();
    }

    internal static bool CreatePath(string pstrPath) {
        bool blnRetValue = AppExPath.FileExist64(pstrPath, 16);
        ;

        if (blnRetValue == false) {
            try {
                DirectoryInfo _ = Directory.CreateDirectory(pstrPath);
                blnRetValue = AppExPath.FileExist64(pstrPath, 16);
            } catch {
                blnRetValue = false;
            }
        }

        return blnRetValue;
    }

    internal static DateTime SmallDate(DateTime pdatDateTime, bool pblnDateOnly = true) {
        DateTime datRetValue;
        int lngYear, lngMonth, lngDay;

        lngYear = pdatDateTime.Year;
        lngMonth = pdatDateTime.Month;
        lngDay = pdatDateTime.Day;

        if (pblnDateOnly == true) {
            datRetValue = new DateTime(lngYear, lngMonth, lngDay);
        } else {
            int lngHour, lngMinute, lngSecond;
            lngHour = pdatDateTime.Hour;
            lngMinute = pdatDateTime.Minute;
            lngSecond = pdatDateTime.Second;
            datRetValue = new DateTime(lngYear, lngMonth, lngDay, lngHour, lngMinute, lngSecond);
        }

        return datRetValue;
    }

    //** PRIVATE
    //********************************************************************************************
    //Return directory Without Ending BackSlash
    private static int InstrEx(string pstrString, string pstrChar, int plngStart = 1) {
        int lngRetValue = -1;

        if (pstrChar.Length > 0) {
            if (plngStart < 1) {
                plngStart = 1;
            }

            if (plngStart <= pstrString.Length) {
                lngRetValue = pstrString.IndexOf(pstrChar, plngStart - 1);
                if (lngRetValue != -1) {
                    lngRetValue = (lngRetValue + 1);
                }
            }
        }

        return lngRetValue;
    } //InstrDx

    private static string MidEx(string pstrString, int plngStartPos, int plngLength = -1) {
        string strRetValue = "";

        if (!string.IsNullOrEmpty(pstrString)) {
            if (plngStartPos <= pstrString.Length) {
                if (plngStartPos > 0) {
                    //from here, work with index instead of position (C# convention)
                    int lngStartIndex = (plngStartPos - 1);

                    if (lngStartIndex < pstrString.Length) {
                        int lngMaxLength = LengthFromIndexEx(pstrString, lngStartIndex);
                        int lngLength;

                        if (plngLength < 0) {
                            //return all available caracter
                            lngLength = lngMaxLength;
                        } else {
                            //return available caracter up to lngMaxLength
                            lngLength = IntNotHigherEx(plngLength, lngMaxLength);
                        }

                        if (lngLength > 0) {
                            strRetValue = pstrString.Substring(lngStartIndex, lngLength);
                        }
                    }
                }
            }
        }

        return strRetValue;
    } //MidEx

    private static int LengthFromIndexEx(string pstrString, int plngIndex) {
        int lngRetValue = 0;

        if (pstrString != null) {
            if (pstrString.Length > 0) {
                int lngIndex = plngIndex;
                if (lngIndex < 0) {
                    lngIndex = 0;
                }

                int lngLength = pstrString.Length;
                if (lngIndex < lngLength) {
                    lngRetValue = (lngLength - lngIndex);
                }
            }
        }

        return lngRetValue;
    } //LengthFromIndex

    //Return value not over plngMaxValue
    private static int IntNotHigherEx(int plngValue, int plngMaxValue) {
        int lngRetValue = plngValue;

        if (lngRetValue > plngMaxValue) {
            lngRetValue = plngMaxValue;
        }

        return lngRetValue;
    } //intNotHigher
}   //AppEx

//ClipboardEx
internal static partial class ClipboardEx {
    internal static bool Clear() {
        bool blnRetValue = false;

        Clipboard.Clear();
        Application.DoEvents();

        string strTest = Clipboard.GetText();
        if (strTest.Length == 0) {
            blnRetValue = true;
        }

        return blnRetValue;
    }

    internal static bool SetText(string pstrText, TextDataFormat ptextDataFormat = TextDataFormat.UnicodeText) {
        bool blnRetValue = false;

        Clipboard.SetText(pstrText, ptextDataFormat);
        Application.DoEvents();
        string strTest = Clipboard.GetText();
        if (strTest == pstrText) {
            blnRetValue = true;
        }

        return blnRetValue;
    }

    internal static string GetText(TextDataFormat ptextDataFormat = TextDataFormat.UnicodeText) {
        string strRetValue = Clipboard.GetText(ptextDataFormat);
        return strRetValue;
    }
}   //ClipboardEx

//Debug
internal static class DebugEx {
    internal static void WriteLineEx(string pstrString, string pstrLeft = "", string pstrRight = "") {
        System.Diagnostics.Debug.WriteLine(pstrLeft + pstrString + pstrRight);
    }   //Debug

    internal static void Exception(Exception pexception, string pstrLabel = "") {
        string strError = ("******************************************\n" + pstrLabel + "\n");
        strError = (strError + "[" + pexception.HResult.ToString() + "]\n");
        strError = (strError + "[" + pexception.Message + "]\n******************************************\n");
        System.Diagnostics.Debug.WriteLine(strError);
    }   //Debug
}  //Debug
