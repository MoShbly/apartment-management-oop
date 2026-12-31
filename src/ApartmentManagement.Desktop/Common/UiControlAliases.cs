#if USE_DEVEXPRESS
global using DesktopForm = DevExpress.XtraEditors.XtraForm;
global using DesktopButton = DevExpress.XtraEditors.SimpleButton;
global using DesktopTextEdit = DevExpress.XtraEditors.TextEdit;
global using DesktopMemo = DevExpress.XtraEditors.MemoEdit;
global using DesktopGrid = DevExpress.XtraGrid.GridControl;
#else
global using DesktopForm = System.Windows.Forms.Form;
global using DesktopButton = System.Windows.Forms.Button;
global using DesktopTextEdit = System.Windows.Forms.TextBox;
global using DesktopMemo = System.Windows.Forms.TextBox;
global using DesktopGrid = System.Windows.Forms.DataGridView;
#endif
