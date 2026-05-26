Imports System
Imports System.Runtime.InteropServices
Imports System.Diagnostics.CodeAnalysis

Imports Inventor

Imports INVCONV.Autodesk.ADN.Utility.InventorUtils
Imports INVCONV.Autodesk.ADN.Utility.CommandUtils
Imports INVCONV.Autodesk.ADN.Utility.RibbonUtils

'------------------------------------------------------------
'// INVCONV Inventor Add-in
'//  
'// Author: Yamashita
'// Creation date: 2015/12/15 16:10:40
'// 
'------------------------------------------------------------
Namespace INVCONV
    <ProgIdAttribute("INVCONV.StandardAddInServer"), _
    GuidAttribute("e4481127-0ba8-4347-ba79-afda916b4354"), _
    ComVisible(True)> _
    Public Class StandardAddInServer
        Implements Inventor.ApplicationAddInServer

        ' Inventor application object.
        Private m_inventorApplication As Inventor.Application

#Region "ApplicationAddInServer Members"

        Public Sub Activate(ByVal addInSiteObject As Inventor.ApplicationAddInSite, ByVal firstTime As Boolean) Implements Inventor.ApplicationAddInServer.Activate

            ' This method is called by Inventor when it loads the AddIn.
            ' The AddInSiteObject provides access to the Inventor Application object.
            ' The FirstTime flag indicates if the AddIn is loaded for the first time.

            ' Initialize AddIn members.
            m_inventorApplication = addInSiteObject.Application

            ' Prevent user from unloading the add-in (except at Inventor shutdown).
            ' This workarounds an issue concerning unloading/reloading an addin that
            ' creates controls in a native Inventor Panel.
            'addInSiteObject.Parent.UserUnloadable = false


            Dim addinType As Type = Me.GetType()

            AdnInventorUtilities.Initialize(m_inventorApplication, addinType)

            ' Add your commands here.
            ' For client commands inherited from AdnCommand you can use 
            ' AdnCommand.AddCommand utility as follow:

            ' CADïœä∑
            AdnCommand.AddCommand(New CadConvertCommand(m_inventorApplication), addinType.Assembly)
            'AdnCommand.AddCommand(new MyCommand2(m_inventorApplication), addinType.Assembly)
            '...

            ' Only after all commands have been added,
            ' load Ribbon UI from customized xml file.
            ' Make sure "InternalName" of above commands is matching 
            ' "internalName" tag described in xml of corresponding command.
            AdnRibbonBuilder.CreateRibbon( _
                m_inventorApplication, _
               addinType, _
               "INVCONV.ribbons.xml")

            'èâä˙èàóùópÇ…ÉçÉOì˙ïtê›íË
            clsLog.IniFile.LogFileName = Now().ToString("yyyyMMdd") & ".log"

        End Sub

        Public Sub Deactivate() Implements Inventor.ApplicationAddInServer.Deactivate

            ' This method is called by Inventor when the AddIn is unloaded.
            ' The AddIn will be unloaded either manually by the user or
            ' when the Inventor session is terminated.

            ' TODO:  Add ApplicationAddInServer.Deactivate implementation

            ' Release objects.
            Marshal.ReleaseComObject(m_inventorApplication)
            m_inventorApplication = Nothing

            System.GC.WaitForPendingFinalizers()
            System.GC.Collect()

        End Sub

        Public ReadOnly Property Automation() As Object Implements Inventor.ApplicationAddInServer.Automation

            ' This property is provided to allow the AddIn to expose an API 
            ' of its own to other programs. Typically, this  would be done by
            ' implementing the AddIn's API interface in a class and returning 
            ' that class object through this property.

            Get
                Return Nothing
            End Get

        End Property

        Public Sub ExecuteCommand(ByVal commandID As Integer) Implements Inventor.ApplicationAddInServer.ExecuteCommand

            ' Note:this method is now obsolete, you should use the 
            ' ControlDefinition functionality for implementing commands.

        End Sub

#End Region

#Region "COM Registration"

        <SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes"), _
         ComRegisterFunction()> _
         Private Shared Sub Register(ByVal t As Type)

            Try

                AdnAddInRegistration.RegisterAddIn(t, _
                    SupportedSoftwareVersionEnum.kSupportedSoftwareVersionGreaterThan, _
                    "15..", _
                    True, _
                    "1")

            Catch

            End Try

        End Sub

        <SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes"), _
        ComUnregisterFunction()> _
        Private Shared Sub Unregister(ByVal t As Type)

            Try

                AdnAddInRegistration.UnregisterAddIn(t)

            Catch

            End Try

        End Sub

        ' This property uses reflection to get the value for the GuidAttribute attached to the class.
        Public Shared ReadOnly Property AddInGuid(ByVal t As Type) As String
            Get
                Dim guid As String = ""
                Try
                    Dim customAttributes() As Object = t.GetCustomAttributes(GetType(GuidAttribute), False)
                    Dim guidAttribute As GuidAttribute = CType(customAttributes(0), GuidAttribute)
                    guid = "{" + guidAttribute.Value.ToString() + "}"
                Finally
                    AddInGuid = guid
                End Try
            End Get
        End Property

#End Region

    End Class

End Namespace

