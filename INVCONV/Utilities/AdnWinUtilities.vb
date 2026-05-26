'/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
' Copyright (c) Autodesk, Inc. All rights reserved 
' Written by Jan Liska & Philippe Leefsma 2011 - ADN/Developer Technical Services
'
' Permission to use, copy, modify, and distribute this software in
' object code form for any purpose and without fee is hereby granted, 
' provided that the above copyright notice appears in all copies and 
' that both that copyright notice and the limited warranty and
' restricted rights notice below appear in all supporting 
' documentation.
'
' AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
' AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
' MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC. 
' DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
' UNINTERRUPTED OR ERROR FREE.
'/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
Imports System.IO
Imports System.Xml
Imports System.Drawing
Imports System.Reflection
Imports System.Collections
Imports System.Windows.Forms
Imports System.Configuration.Install
Imports System.Runtime.InteropServices

Namespace Autodesk.ADN.Utility.WinUtils

    Public Class CommonUtils
        <DllImport("kernel32.dll")> _
        Private Shared Function GetCurrentProcess() As IntPtr
        End Function

        <DllImport("kernel32.dll", CharSet:=CharSet.Auto)> _
        Private Shared Function GetModuleHandle(ByVal moduleName As String) As IntPtr
        End Function

        <DllImport("kernel32", CharSet:=CharSet.Auto, SetLastError:=True)> _
        Private Shared Function GetProcAddress(ByVal hModule As IntPtr, <MarshalAs(UnmanagedType.LPStr)> ByVal procName As String) As IntPtr
        End Function

        <DllImport("kernel32.dll", CharSet:=CharSet.Auto, SetLastError:=True)> _
        Private Shared Function IsWow64Process(ByVal hProcess As IntPtr, ByRef wow64Process As Boolean) As <MarshalAs(UnmanagedType.Bool)> Boolean
        End Function

        'The function determins whether a method exists in the export table of a certain module. 
        Private Shared Function Win32MethodExist(ByVal moduleName As String, ByVal methodName As String) As Boolean
            Dim moduleHandle As IntPtr = GetModuleHandle(moduleName)

            If moduleHandle = IntPtr.Zero Then
                Return False
            End If

            Return (GetProcAddress(moduleHandle, methodName) <> IntPtr.Zero)
        End Function

        Public Shared Function Is64BitOperatingSystem() As Boolean
            ' 64-bit programs run only on Win64
            If IntPtr.Size = 8 Then
                Return True
            End If

            ' 32-bit programs run on both 32-bit and 64-bit Windows 
            Dim flag As Boolean
            Return ((Win32MethodExist("kernel32.dll", "IsWow64Process") AndAlso IsWow64Process(GetCurrentProcess(), flag)) AndAlso flag)
        End Function

        ' <summary>
        ' The function determines whether the operating system of the 
        ' current machine of any remote machine is a 64-bit operating 
        ' system through Windows Management Instrumentation (WMI).
        ' </summary>
        ' <param name="machineName">
        ' The full computer name or IP address of the target machine. "." 
        ' or null means the local machine.
        ' </param>
        ' <param name="domain">
        ' NTLM domain name. If the parameter is null, NTLM authentication 
        ' will be used and the NTLM domain of the current user will be used.
        ' </param>
        ' <param name="userName">
        ' The user name to be used for the connection operation. If the 
        ' user name is from a domain other than the current domain, the 
        ' string may contain the domain name and user name, separated by a 
        ' backslash: string 'username' = "DomainName\\UserName". If the 
        ' parameter is null, the connection will use the currently logged-
        ' on user
        ' </param>
        ' <param name="password">
        ' The password for the specified user.
        ' </param>
        ' <returns>
        ' The function returns true if the operating system is 64-bit; 
        ' otherwise, it returns false.
        ' </returns>
        ' <exception cref="System.Management.ManagementException">
        ' The ManagementException exception is generally thrown with the  
        ' error code: System.Management.ManagementStatus.InvalidParameter.
        ' You need to check whether the parameters for ConnectionOptions 
        ' (e.g. user name, password, domain) are set correctly.
        ' </exception>
        ' <exception cref="System.Runtime.InteropServices.COMException">
        ' A common error accompanied with the COMException is "The RPC 
        ' server is unavailable. (Exception from HRESULT: 0x800706BA)". 
        ' This is usually caused by the firewall on the target machine that 
        ' blocks the WMI connection or some network problem.
        ' </exception>
        'public static bool Is64BitOperatingSystem(
        '    string machineName,
        '    string domain, 
        '    string userName, 
        '    string password)
        '{
        '    ConnectionOptions options = null;
        '    if (!string.IsNullOrEmpty(userName))
        '    {
        '        // Build a ConnectionOptions object for the remote connection 
        '        // if you plan to connect to the remote with a different user 
        '        // name and password than the one you are currently using.
        '        options = new ConnectionOptions();
        '        options.Username = userName;
        '        options.Password = password;
        '        options.Authority = "NTLMDOMAIN:" + domain;
        '    }
        '    // Else the connection will use the currently logged-on user

        '    // Make a connection to the target computer.
        '    ManagementScope scope = new ManagementScope("\\\\" +
        '        (string.IsNullOrEmpty(machineName) ? "." : machineName) +
        '        "\\root\\cimv2", options);
        '    scope.Connect();

        '    // Query Win32_Processor.AddressWidth which dicates the current 
        '    // operating mode of the processor (on a 32-bit OS, it would be 
        '    // "32"; on a 64-bit OS, it would be "64").
        '    // Note: Win32_Processor.DataWidth indicates the capability of 
        '    // the processor. On a 64-bit processor, it is "64".
        '    // Note: Win32_OperatingSystem.OSArchitecture tells the bitness
        '    // of OS too. On a 32-bit OS, it would be "32-bit". However, it 
        '    // is only available on Windows Vista and newer OS.
        '    ObjectQuery query = new ObjectQuery(
        '        "SELECT AddressWidth FROM Win32_Processor");

        '    // Perform the query and get the result.
        '    ManagementObjectSearcher searcher = new ManagementObjectSearcher(scope, query);
        '    ManagementObjectCollection queryCollection = searcher.Get();
        '    foreach (ManagementObject queryObj in queryCollection)
        '    {
        '        if (queryObj["AddressWidth"].ToString() == "64")
        '        {
        '            return true;
        '        }
        '    }

        '    return false;
        '}

        Public Shared Function GetOsVersion(ByVal checkSP As Boolean) As String
            Dim os As OperatingSystem = Environment.OSVersion

            Dim operatingSystem As String = "Unknown"

            If os.Platform = PlatformID.Win32Windows Then
                'This is a pre-NT version of Windows 
                Select Case os.Version.Minor
                    Case 0
                        operatingSystem = "95"
                        Exit Select
                    Case 10
                        If os.Version.Revision.ToString() = "2222A" Then
                            operatingSystem = "98SE"
                        Else
                            operatingSystem = "98"
                        End If
                        Exit Select
                    Case 90
                        operatingSystem = "Me"
                        Exit Select
                    Case Else
                        Exit Select
                End Select
            ElseIf os.Platform = PlatformID.Win32NT Then
                Select Case os.Version.Major
                    Case 3
                        operatingSystem = "NT 3.51"
                        Exit Select
                    Case 4
                        operatingSystem = "NT 4.0"
                        Exit Select
                    Case 5
                        If os.Version.Minor = 0 Then
                            operatingSystem = "2000"
                        Else
                            operatingSystem = "XP"
                        End If
                        Exit Select
                    Case 6
                        If os.Version.Minor = 0 Then
                            operatingSystem = "Vista"
                        Else
                            operatingSystem = "7"
                        End If
                        Exit Select
                    Case Else
                        Exit Select
                End Select
            End If

            'Make sure we actually got something in our OS check 
            'We don't want to just return " Service Pack 2" or " 32-bit" 
            If operatingSystem <> "" Then
                operatingSystem = "Windows " & operatingSystem

                If os.ServicePack <> "" AndAlso checkSP Then
                    operatingSystem += " " & os.ServicePack
                End If
            End If

            Return operatingSystem
        End Function
    End Class

    Public Class InstallUtils
        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '//Use: Enums for install options
        '//
        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        Public Enum InstallModeEnum
            kRegistryFree = 0
            kRegistry = 1
            kBoth = 2
        End Enum

        Public Enum RegFreeModeEnum
            kVersionDep
            kVersionIndep
            kUserOverride
        End Enum

        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '//Use: Generates path for .addin file
        '//
        '///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        Public Shared Function GenerateAddinFileLocation(ByVal mode As RegFreeModeEnum, ByVal version As String) As String
            Dim user As String = System.Environment.UserName

            Dim os As String = Autodesk.ADN.Utility.WinUtils.CommonUtils.GetOsVersion(False)

            Select Case mode
                Case RegFreeModeEnum.kVersionIndep

                    Select Case os
                        Case "Windows XP"
                            Return "C:\Documents and Settings\All Users\Application Data\Autodesk\Inventor Addins\"

                        Case "Windows Vista", "Windows 7"
                            Return "C:\ProgramData\Autodesk\Inventor Addins\"
                        Case Else

                            Exit Select
                    End Select
                    Exit Select

                Case RegFreeModeEnum.kVersionDep

                    Select Case os
                        Case "Windows XP"
                            Return "C:\Documents and Settings\All Users\Application Data\Autodesk\" & version & "\Addins\"

                        Case "Windows Vista", "Windows 7"
                            Return "C:\ProgramData\Autodesk\" & version & "\Addins\"
                        Case Else

                            Exit Select
                    End Select
                    Exit Select

                Case RegFreeModeEnum.kUserOverride
                    Select Case os
                        Case "Windows XP"
                            Return "C:\Documents and Settings\" & user & "\Application Data\Autodesk\" & version & "\Addins\"

                        Case "Windows Vista", "Windows 7"
                            Return "C:\Users\" & user & "\AppData\Roaming\Autodesk\" & version & "\Addins\"
                        Case Else

                            Exit Select
                    End Select
                    Exit Select
                Case Else

                    Exit Select
            End Select

            Throw New InstallException()
        End Function

        '///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '//Use: Registry-Free Install / Uninstall
        '//
        '///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        Public Shared Function InstallRegistryFree(ByVal stateSaver As IDictionary, ByVal mode As RegFreeModeEnum, ByVal version As String) As String
            Return InstallRegistryFree(stateSaver, Assembly.GetExecutingAssembly(), mode, version)
        End Function

        Public Shared Function InstallRegistryFree(ByVal stateSaver As IDictionary, ByVal Asm As Assembly, ByVal mode As RegFreeModeEnum, ByVal version As String) As String
            Try
                Dim asmFile As New FileInfo(Asm.Location)

                Dim addinFile As FileInfo = Nothing

                For Each fileInfo As FileInfo In asmFile.Directory.GetFiles()
                    If fileInfo.Extension.ToLower() = ".addin" Then
                        addinFile = fileInfo
                        Exit For
                    End If
                Next

                If addinFile Is Nothing Then
                    Throw New InstallException()
                End If

                Dim xmldoc As New XmlDocument()
                xmldoc.Load(addinFile.FullName)

                Dim node As XmlNode = xmldoc.GetElementsByTagName("Assembly")(0)

                If node Is Nothing Then
                    Throw New InstallException()
                End If

                node.InnerText = asmFile.FullName

                Dim addinFilenameDest As String = GenerateAddinFileLocation(mode, version)

                If Not Directory.Exists(addinFilenameDest) Then
                    Directory.CreateDirectory(addinFilenameDest)
                End If

                addinFilenameDest += addinFile.Name

                If File.Exists(addinFilenameDest) Then
                    File.Delete(addinFilenameDest)
                End If

                ' copy the addin to target folder according to OS type and all users/separate users
                xmldoc.Save(addinFilenameDest)

                addinFile.Delete()

                Return addinFilenameDest
            Catch
                Throw New InstallException("Error installing .addin file!")
            End Try
        End Function

        Public Shared Sub UninstallRegistryFree(ByVal savedState As IDictionary, ByVal pathToAddinFile As String)
            If File.Exists(pathToAddinFile) Then
                File.Delete(pathToAddinFile)
            End If
        End Sub

        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        '//Use: Registry Install / Uninstall
        '//
        '///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        Public Shared Sub InstallRegistry(ByVal stateSaver As IDictionary, ByVal asm As Assembly)
            If Autodesk.ADN.Utility.WinUtils.CommonUtils.Is64BitOperatingSystem() Then
                RegAsm64("/codebase", asm)
            Else
                Dim regsrv As New RegistrationServices()

                regsrv.RegisterAssembly(asm, AssemblyRegistrationFlags.SetCodeBase)
            End If
        End Sub

        Public Shared Sub UninstallRegistry(ByVal savedState As IDictionary, ByVal asm As Assembly)
            If Autodesk.ADN.Utility.WinUtils.CommonUtils.Is64BitOperatingSystem() Then
                RegAsm64("/u", asm)
            Else
                Dim regsrv As New RegistrationServices()
                regsrv.UnregisterAssembly(asm)
            End If
        End Sub

        'from http://resnikb.wordpress.com/2009/05/21/installing-the-same-managed-addin-in-32bit-and-64bit-autodesk-inventor/.
        Public Shared Sub RegAsm64(ByVal parameters As String)
            RegAsm64(parameters, Assembly.GetExecutingAssembly())
        End Sub

        Public Shared Sub RegAsm64(ByVal parameters As String, ByVal asm As Assembly)

            Dim net_base As String = _
              Path.GetFullPath( _
                Path.Combine( _
                  RuntimeEnvironment.GetRuntimeDirectory(), "..\.."))

            Dim to_execString As String = _
              String.Concat( _
                net_base, _
                "\Framework64\", _
                RuntimeEnvironment.GetSystemVersion(), _
                "\regasm.exe")

            Dim dll_path As String = asm.Location

            If Not (File.Exists(to_execString)) Then
                MessageBox.Show("Failed to find RegAsm", "Installer Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
                Exit Sub
            End If

            Dim oProcess As Process = New Process
            oProcess.StartInfo.CreateNoWindow = True
            oProcess.StartInfo.ErrorDialog = False
            oProcess.StartInfo.UseShellExecute = False
            oProcess.StartInfo.FileName = to_execString
            oProcess.StartInfo.Arguments = _
              " " & parameters & "     " & """" & dll_path & """"

            oProcess.Start()
            oProcess.WaitForExit()

        End Sub

    End Class

    '////////////////////////////////////////////////////////////
    '// Use: a small utility class to create child dialogs
    '//
    '////////////////////////////////////////////////////////////
    Public Class WindowWrapper
        Implements System.Windows.Forms.IWin32Window
        Private mHwnd As IntPtr

        Public Sub New(ByVal handle As IntPtr)
            mHwnd = handle
        End Sub

        Public ReadOnly Property Handle() As IntPtr Implements IWin32Window.Handle
            Get
                Return mHwnd
            End Get
        End Property
    End Class

    '/////////////////////////////////////////////////////////////////////////////////////////////
    '// Description:
    '//
    '/////////////////////////////////////////////////////////////////////////////////////////////
    Public NotInheritable Class PictureDispConverter
        <DllImport("OleAut32.dll", EntryPoint:="OleCreatePictureIndirect", ExactSpelling:=True, PreserveSig:=False)> _
        Private Shared Function OleCreatePictureIndirect(<MarshalAs(UnmanagedType.AsAny)> ByVal picdesc As Object, ByRef iid As Guid, <MarshalAs(UnmanagedType.Bool)> ByVal fOwn As Boolean) As stdole.IPictureDisp
        End Function

        Shared iPictureDispGuid As Guid = GetType(stdole.IPictureDisp).GUID

        Private NotInheritable Class PICTDESC
            Private Sub New()
            End Sub
            'Picture Types
            Public Const PICTYPE_UNINITIALIZED As Short = -1
            Public Const PICTYPE_NONE As Short = 0
            Public Const PICTYPE_BITMAP As Short = 1
            Public Const PICTYPE_METAFILE As Short = 2
            Public Const PICTYPE_ICON As Short = 3
            Public Const PICTYPE_ENHMETAFILE As Short = 4

            <StructLayout(LayoutKind.Sequential)> _
            Public Class Icon
                Friend cbSizeOfStruct As Integer = Marshal.SizeOf(GetType(PICTDESC.Icon))
                Friend picType As Integer = PICTDESC.PICTYPE_ICON
                Friend hicon As IntPtr = IntPtr.Zero
                Friend unused1 As Integer
                Friend unused2 As Integer

                Friend Sub New(ByVal icon__1 As System.Drawing.Icon)
                    Me.hicon = icon__1.ToBitmap().GetHicon()
                End Sub
            End Class

            <StructLayout(LayoutKind.Sequential)> _
            Public Class Bitmap
                Friend cbSizeOfStruct As Integer = Marshal.SizeOf(GetType(PICTDESC.Bitmap))
                Friend picType As Integer = PICTDESC.PICTYPE_BITMAP
                Friend hbitmap As IntPtr = IntPtr.Zero
                Friend hpal As IntPtr = IntPtr.Zero
                Friend unused As Integer

                Friend Sub New(ByVal bitmap__1 As System.Drawing.Bitmap)
                    Me.hbitmap = bitmap__1.GetHbitmap()
                End Sub
            End Class
        End Class

        Public Shared Function ToIPictureDisp(ByVal icon As System.Drawing.Icon) As stdole.IPictureDisp
            Dim pictIcon As New PICTDESC.Icon(icon)

            Return OleCreatePictureIndirect(pictIcon, iPictureDispGuid, True)
        End Function

        Public Shared Function ToIPictureDisp(ByVal bmp As System.Drawing.Bitmap) As stdole.IPictureDisp
            Dim pictBmp As New PICTDESC.Bitmap(bmp)

            Return OleCreatePictureIndirect(pictBmp, iPictureDispGuid, True)
        End Function
    End Class

    '///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    '// Use: 
    '//
    '///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    Public Class AdnTimer
        Private _previous As DateTime

        Public Sub New()
            _previous = DateTime.Now
        End Sub

        Public ReadOnly Property ElapsedSeconds() As Double
            Get
                Dim Now As DateTime = DateTime.Now
                Dim Elaspsed As TimeSpan = Now.Subtract(_previous)

                _previous = Now

                Return Elaspsed.TotalSeconds
            End Get
        End Property
    End Class
End Namespace

