using System;
using System.ComponentModel;
using JinDI_SmsComLib;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000258 RID: 600
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FoxSMSControl : SmsControlClass
	{
		// Token: 0x06001BBE RID: 7102 RVA: 0x000AED48 File Offset: 0x000ACF48
		public FoxSMSControl()
		{
			base.ConnectModemResult += new _ISmsControlEvents_ConnectModemResultEventHandler(this, (UIntPtr)ldftn(OO_OO0_.o__.));
			base.NewMessage += new _ISmsControlEvents_NewMessageEventHandler(this, (UIntPtr)ldftn(OO_OO0_.o__.));
			base.ReceivedCall += new _ISmsControlEvents_ReceivedCallEventHandler(this, (UIntPtr)ldftn(OO_OO0_.o__.));
			base.SentMsgStatus += new _ISmsControlEvents_SentMsgStatusEventHandler(this, (UIntPtr)ldftn(OO_OO0_.o__.));
			base.SimCardNoMemory += new _ISmsControlEvents_SimCardNoMemoryEventHandler(this, (UIntPtr)ldftn(Oo00._oo.));
			base.SimCardNoMoney += new _ISmsControlEvents_SimCardNoMoneyEventHandler(this, (UIntPtr)ldftn(OO_OO0_.o__.));
			this.AutoDelMsg = true;
			this.Settings = 0;
			this.CountryCode = "86";
			this.SyncWorkMode = false;
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001BBF RID: 7103 RVA: 0x000AEDE7 File Offset: 0x000ACFE7
		public bool Ready
		{
			get
			{
				return !base.IsOpen;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x000AEDF2 File Offset: 0x000ACFF2
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x000AEDFA File Offset: 0x000ACFFA
		public int BaudRate
		{
			get
			{
				return base.Settings;
			}
			set
			{
				base.Settings = value;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x000AEE04 File Offset: 0x000AD004
		public int SimMsgCount
		{
			get
			{
				short result = 0;
				OO_00oOO.FoxSMS.GetSimNum(out result);
				return (int)result;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x000AEE24 File Offset: 0x000AD024
		public int SimMsgcapacity
		{
			get
			{
				short num = 0;
				return (int)OO_00oOO.FoxSMS.GetSimNum(out num);
			}
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000AEE40 File Offset: 0x000AD040
		private void <<EMPTY_NAME>>(bool A_0)
		{
			ConnectModemResultEventArgs connectModemResultEventArgs = new ConnectModemResultEventArgs(A_0);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "ConnectModemResult", new object[]
			{
				connectModemResultEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000AEE78 File Offset: 0x000AD078
		private void <<EMPTY_NAME>>(short A_0, short A_1, string A_2, string A_3, DateTime A_4)
		{
			NewMessageEventArgs newMessageEventArgs = new NewMessageEventArgs(A_0, A_1, A_2, A_3, A_4);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "NewMessage", new object[]
			{
				newMessageEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000AEEB4 File Offset: 0x000AD0B4
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (Operators.CompareString(this.OO_OO0_.o__., A_0, true) == 0 && (DateTime.Now - this.OO_OO0_.o__.).TotalSeconds < 4.0)
			{
				this.OO_OO0_.o__. = A_0;
				this.OO_OO0_.o__. = DateTime.Now;
				return;
			}
			this.OO_OO0_.o__. = A_0;
			this.OO_OO0_.o__. = DateTime.Now;
			ReceivedCallEventArgs receivedCallEventArgs = new ReceivedCallEventArgs(A_0);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "ReceivedCall", new object[]
			{
				receivedCallEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000AEF40 File Offset: 0x000AD140
		private void <<EMPTY_NAME>>(uint A_0, string A_1, string A_2, short A_3, bool A_4)
		{
			SentMsgStatusEventArgs sentMsgStatusEventArgs = new SentMsgStatusEventArgs(A_0, A_1, A_2, A_3, A_4);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SentMsgStatus", new object[]
			{
				sentMsgStatusEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000AEF7B File Offset: 0x000AD17B
		private void <<EMPTY_NAME>>()
		{
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SimCardNoMemory", null, false, "项目", false);
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x000AEF95 File Offset: 0x000AD195
		private void <<EMPTY_NAME>>()
		{
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SimCardNoMoney", null, false, "项目", false);
		}

		// Token: 0x04000BCF RID: 3023
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BD0 RID: 3024
		private DateTime <<EMPTY_NAME>>;
	}
}
