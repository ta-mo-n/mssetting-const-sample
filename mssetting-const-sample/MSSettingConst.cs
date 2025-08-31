namespace mssetting_const_sample
{
    internal static class MSSettingConst
    {
        // ---------------- システム ----------------
        public static class System
        {
            /// <summary>ディスプレイ設定</summary>
            public const string Display = "ms-settings:display";
            /// <summary>グラフィックの設定</summary>
            public const string GraphicsSettings = "ms-settings:display-advancedgraphics";
            /// <summary>表示スケールの詳細設定</summary>
            public const string DisplayAdvanced = "ms-settings:display-advanced";
            /// <summary>夜間モードの設定</summary>
            public const string NightLight = "ms-settings:nightlight";
            /// <summary>(ワイヤレスディスプレイへの)接続</summary>
            public const string WirelessDisplay = "ms-settings-connectabledevices:devicediscovery";
            /// <summary>サウンド</summary>
            public const string Sound = "ms-settings:sound";
            /// <summary>アプリの音量とデバイスの設定</summary>
            public const string AppVolumeDevice = "ms-settings:apps-volume";
            /// <summary>サウンドデバイスを管理する</summary>
            public const string SoundDevices = "ms-settings:sound-devices";
            /// <summary>通知とアクション</summary>
            public const string Notifications = "ms-settings:notifications";
            /// <summary>集中モード</summary>
            public const string FocusAssist = "ms-settings:quiethours";
            /// <summary>電源とスリープ</summary>
            public const string PowerSleep = "ms-settings:powersleep";
            /// <summary>バッテリー</summary>
            public const string Battery = "ms-settings:batterysaver";
            /// <summary>バッテリー残量に影響を及ぼしているアプリ</summary>
            public const string BatteryUsageDetails = "ms-settings:batterysaver-usagedetails";
            /// <summary>ストレージ</summary>
            public const string Storage = "ms-settings:storagesense";
            /// <summary>ストレージセンサー</summary>
            public const string StoragePolicies = "ms-settings:storagepolicies";
            /// <summary>新しいコンテンツの保存先を変更する</summary>
            public const string SaveLocations = "ms-settings:savelocations";
            /// <summary>タブレットモード</summary>
            public const string TabletMode = "ms-settings:tabletmode";
            /// <summary>マルチタスク</summary>
            public const string Multitasking = "ms-settings:multitasking";
            /// <summary>この PC へのプロジェクション</summary>
            public const string Project = "ms-settings:project";
            /// <summary>共有エクスペリエンス</summary>
            public const string CrossDevice = "ms-settings:crossdevice";
            /// <summary>クリップボード</summary>
            public const string Clipboard = "ms-settings:clipboard";
            /// <summary>リモート デスクトップ</summary>
            public const string RemoteDesktop = "ms-settings:remotedesktop";
            /// <summary>バージョン情報</summary>
            public const string About = "ms-settings:about";
        }

        // ---------------- デバイス ----------------
        public static class Devices
        {
            /// <summary>Bluetooth とその他のデバイス</summary>
            public const string Bluetooth = "ms-settings:bluetooth";
            /// <summary>プリンターとスキャナー</summary>
            public const string Printers = "ms-settings:printers";
            /// <summary>マウス</summary>
            public const string Mouse = "ms-settings:mousetouchpad";
            /// <summary>タッチパッド</summary>
            public const string Touchpad = "ms-settings:devices-touchpad";
            /// <summary>入力</summary>
            public const string Typing = "ms-settings:typing";
            /// <summary>ペンと Windows Ink</summary>
            public const string Pen = "ms-settings:pen";
            /// <summary>自動再生</summary>
            public const string AutoPlay = "ms-settings:autoplay";
            /// <summary>USB</summary>
            public const string Usb = "ms-settings:usb";
            /// <summary>ホイール</summary>
            public const string Wheel = "ms-settings:wheel";
        }

        // ---------------- 電話 ----------------
        public static class Phone
        {
            /// <summary>電話</summary>
            public const string Phone_MS = "ms-settings:mobile-devices";
            /// <summary>スマートフォンの追加</summary>
            public const string AddPhone = "ms-settings:mobile-devices-addphone";
            /// <summary>スマホ同期</summary>
            public const string AddPhoneDirect = "ms-settings:mobile-devices-addphone-direct";
        }

        // ---------------- ネットワーク ----------------
        public static class Network
        {
            /// <summary>状態</summary>
            public const string Status = "ms-settings:network-status";
            /// <summary>Wi-Fi</summary>
            public const string Wifi = "ms-settings:network-wifi";
            /// <summary>イーサネット</summary>
            public const string Ethernet = "ms-settings:network-ethernet";
            /// <summary>携帯電話</summary>
            public const string Cellular = "ms-settings:network-cellular";
            /// <summary>ダイヤルアップ</summary>
            public const string Dialup = "ms-settings:network-dialup";
            /// <summary>VPN</summary>
            public const string Vpn = "ms-settings:network-vpn";
            /// <summary>機内モード</summary>
            public const string AirplaneMode = "ms-settings:network-airplanemode";
            /// <summary>モバイルホットスポット</summary>
            public const string MobileHotspot = "ms-settings:network-mobilehotspot";
            /// <summary>プロキシ</summary>
            public const string Proxy = "ms-settings:network-proxy";
        }

        // ---------------- 個人用設定 ----------------
        public static class Personalization
        {
            /// <summary>背景</summary>
            public const string Background = "ms-settings:personalization-background";
            /// <summary>色</summary>
            public const string Colors = "ms-settings:personalization-colors";
            /// <summary>ロック画面</summary>
            public const string LockScreen = "ms-settings:lockscreen";
            /// <summary>テーマ</summary>
            public const string Themes = "ms-settings:themes";
            /// <summary>フォント</summary>
            public const string Fonts = "ms-settings:fonts";
            /// <summary>スタート</summary>
            public const string Start = "ms-settings:personalization-start";
            /// <summary>スタートに表示するフォルダー</summary>
            public const string StartPlaces = "ms-settings:personalization-start-places";
            /// <summary>タスクバー</summary>
            public const string Taskbar = "ms-settings:taskbar";
        }

        // ---------------- アプリ ----------------
        public static class Apps
        {
            /// <summary>アプリと機能</summary>
            public const string AppsFeatures = "ms-settings:appsfeatures";
            /// <summary>既定のアプリ</summary>
            public const string DefaultApps = "ms-settings:defaultapps";
            /// <summary>オフライン マップ</summary>
            public const string Maps = "ms-settings:maps";
            /// <summary>Web サイト用のアプリ</summary>
            public const string AppsForWebsites = "ms-settings:appsforwebsites";
            /// <summary>ビデオ再生</summary>
            public const string VideoPlayback = "ms-settings:videoplayback";
            /// <summary>スタートアップ</summary>
            public const string StartupApps = "ms-settings:startupapps";
            /// <summary>オプション機能</summary>
            public const string OptionalFeatures = "ms-settings:optionalfeatures";
        }

        // ---------------- アカウント ----------------
        public static class Accounts
        {
            /// <summary>ユーザーの情報</summary>
            public const string YourInfo = "ms-settings:yourinfo";
            /// <summary>メールとアカウント</summary>
            public const string EmailAccounts = "ms-settings:emailandaccounts";
            /// <summary>サインインオプション</summary>
            public const string SignInOptions = "ms-settings:signinoptions";
            /// <summary>Windows Hello 顔認証</summary>
            public const string HelloFace = "ms-settings:signinoptions-launchfaceenrollment";
            /// <summary>Windows Hello 指紋認証</summary>
            public const string HelloFingerprint = "ms-settings:signinoptions-launchfingerprintenrollment";
            /// <summary>Windows Hello セキュリティキー認証</summary>
            public const string HelloSecurityKey = "ms-settings:signinoptions-launchsecuritykeyenrollment";
            /// <summary>職場または学校にアクセス</summary>
            public const string Workplace = "ms-settings:workplace";
            /// <summary>家族とその他のユーザー</summary>
            public const string OtherUsers = "ms-settings:otherusers";
            /// <summary>キオスクモードを設定する</summary>
            public const string AssignedAccess = "ms-settings:assignedaccess";
            /// <summary>設定の同期</summary>
            public const string Sync = "ms-settings:sync";
        }

        // ---------------- 時刻と言語 ----------------
        public static class TimeLanguage
        {
            /// <summary>日付と時刻</summary>
            public const string DateTime = "ms-settings:dateandtime";
            /// <summary>地域</summary>
            public const string Region = "ms-settings:regionformatting";
            /// <summary>言語</summary>
            public const string Language = "ms-settings:regionlanguage";
            /// <summary>Microsoft IME</summary>
            public const string MicrosoftIme = "ms-settings:regionlanguage-jpnime";
            /// <summary>音声認識</summary>
            public const string Speech = "ms-settings:speech";
        }

        // ---------------- ゲーム ----------------
        public static class Gaming
        {
            /// <summary>Xbox Game Bar</summary>
            public const string GameBar = "ms-settings:gaming-gamebar";
            /// <summary>キャプチャ</summary>
            public const string Captures = "ms-settings:gaming-gamedvr";
            /// <summary>ゲームモード</summary>
            public const string GameMode = "ms-settings:gaming-gamemode";
            /// <summary>Xbox ネットワーク</summary>
            public const string XboxNetworking = "ms-settings:gaming-xboxnetworking";
        }

        // ---------------- 簡単操作 ----------------
        public static class EaseOfAccess
        {
            /// <summary>ディスプレイ</summary>
            public const string Display = "ms-settings:easeofaccess-display";
            /// <summary>マウスポインター</summary>
            public const string CursorPointer = "ms-settings:easeofaccess-cursorandpointersize";
            /// <summary>テキストカーソル</summary>
            public const string TextCursor = "ms-settings:easeofaccess-cursor";
            /// <summary>拡大鏡</summary>
            public const string Magnifier = "ms-settings:easeofaccess-magnifier";
            /// <summary>カラーフィルター</summary>
            public const string ColorFilter = "ms-settings:easeofaccess-colorfilter";
            /// <summary>ハイコントラスト</summary>
            public const string HighContrast = "ms-settings:easeofaccess-highcontrast";
            /// <summary>ナレーター</summary>
            public const string Narrator = "ms-settings:easeofaccess-narrator";
            /// <summary>オーディオ</summary>
            public const string Audio = "ms-settings:easeofaccess-audio";
            /// <summary>字幕</summary>
            public const string ClosedCaptioning = "ms-settings:easeofaccess-closedcaptioning";
            /// <summary>音声認識</summary>
            public const string SpeechRecognition = "ms-settings:easeofaccess-speechrecognition";
            /// <summary>キーボード</summary>
            public const string Keyboard = "ms-settings:easeofaccess-keyboard";
            /// <summary>マウス</summary>
            public const string Mouse = "ms-settings:easeofaccess-mouse";
            /// <summary>視線制御</summary>
            public const string EyeControl = "ms-settings:easeofaccess-eyecontrol";
        }

        // ---------------- 検索 ----------------
        public static class Search
        {
            /// <summary>アクセス許可と履歴</summary>
            public const string Permissions = "ms-settings:search-permissions";
            /// <summary>Windows の検索</summary>
            public const string WindowsSearch = "ms-settings:cortana-windowssearch";
        }

        // ---------------- プライバシー ----------------
        public static class Privacy
        {
            public const string General = "ms-settings:privacy-general";
            public const string Speech = "ms-settings:privacy-speech";
            public const string InkingTyping = "ms-settings:privacy-speechtyping";
            public const string Feedback = "ms-settings:privacy-feedback";
            public const string ActivityHistory = "ms-settings:privacy-activityhistory";
            public const string Location = "ms-settings:privacy-location";
            public const string Camera = "ms-settings:privacy-webcam";
            public const string Microphone = "ms-settings:privacy-microphone";
            public const string VoiceActivation = "ms-settings:privacy-voiceactivation";
            public const string Notifications = "ms-settings:privacy-notifications";
            public const string AccountInfo = "ms-settings:privacy-accountinfo";
            public const string Contacts = "ms-settings:privacy-contacts";
            public const string Calendar = "ms-settings:privacy-calendar";
            public const string PhoneCalls = "ms-settings:privacy-phonecalls";
            public const string CallHistory = "ms-settings:privacy-callhistory";
            public const string Email = "ms-settings:privacy-email";
            public const string Tasks = "ms-settings:privacy-tasks";
            public const string Messaging = "ms-settings:privacy-messaging";
            public const string Radios = "ms-settings:privacy-radios";
            public const string OtherDevices = "ms-settings:privacy-customdevices";
            public const string BackgroundApps = "ms-settings:privacy-backgroundapps";
            public const string AppDiagnostics = "ms-settings:privacy-appdiagnostics";
            public const string AutomaticFileDownloads = "ms-settings:privacy-automaticfiledownloads";
            public const string Documents = "ms-settings:privacy-documents";
            public const string Pictures = "ms-settings:privacy-pictures";
            public const string Videos = "ms-settings:privacy-videos";
            public const string FileSystem = "ms-settings:privacy-broadfilesystemaccess";
        }

        // ---------------- 更新とセキュリティ ----------------
        public static class UpdateSecurity
        {
            public const string WindowsUpdate = "ms-settings:windowsupdate";
            public const string CheckForUpdates = "ms-settings:windowsupdate-action";
            public const string AdvancedOptions = "ms-settings:windowsupdate-options";
            public const string RestartOptions = "ms-settings:windowsupdate-restartoptions";
            public const string UpdateHistory = "ms-settings:windowsupdate-history";
            public const string ActiveHours = "ms-settings:windowsupdate-activehours";
            public const string DeliveryOptimization = "ms-settings:delivery-optimization";
            public const string WindowsSecurity = "ms-settings:windowsdefender";
            public const string Backup = "ms-settings:backup";
            public const string Troubleshoot = "ms-settings:troubleshoot";
            public const string Recovery = "ms-settings:recovery";
            public const string Activation = "ms-settings:activation";
            public const string FindMyDevice = "ms-settings:findmydevice";
            public const string Developers = "ms-settings:developers";
            public const string WindowsInsider = "ms-settings:windowsinsider";
        }

        // ---------------- Mixed Reality ----------------
        public static class MixedReality
        {
            public const string Audio = "ms-settings:holographic-audio";
            public const string Environment = "ms-settings:privacy-holographic-environment";
            public const string Headset = "ms-settings:holographic-headset";
            public const string Management = "ms-settings:holographic-management";
        }
    }
}
