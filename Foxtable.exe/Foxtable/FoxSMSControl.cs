using System;
using System.ComponentModel;
using JinDI_SmsComLib;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000265 RID: 613
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FoxSMSControl : SmsControlClass
	{
		// Token: 0x06001D0D RID: 7437 RVA: 0x000C7170 File Offset: 0x000C5370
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

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x000C720F File Offset: 0x000C540F
		public bool Ready
		{
			get
			{
				return !base.IsOpen;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x000C721A File Offset: 0x000C541A
		// (set) Token: 0x06001D10 RID: 7440 RVA: 0x000C7222 File Offset: 0x000C5422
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

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x000C722C File Offset: 0x000C542C
		public int SimMsgCount
		{
			get
			{
				short result = 0;
				OO_00oOO.FoxSMS.GetSimNum(out result);
				return (int)result;
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x000C724C File Offset: 0x000C544C
		public int SimMsgcapacity
		{
			get
			{
				short num = 0;
				return (int)OO_00oOO.FoxSMS.GetSimNum(out num);
			}
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x000C7268 File Offset: 0x000C5468
		private void <<EMPTY_NAME>>(bool A_0)
		{
			ConnectModemResultEventArgs connectModemResultEventArgs = new ConnectModemResultEventArgs(A_0);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "ConnectModemResult", new object[]
			{
				connectModemResultEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x000C72A0 File Offset: 0x000C54A0
		private void <<EMPTY_NAME>>(short A_0, short A_1, string A_2, string A_3, DateTime A_4)
		{
			NewMessageEventArgs newMessageEventArgs = new NewMessageEventArgs(A_0, A_1, A_2, A_3, A_4);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "NewMessage", new object[]
			{
				newMessageEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x000C72DC File Offset: 0x000C54DC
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

		// Token: 0x06001D16 RID: 7446 RVA: 0x000C7368 File Offset: 0x000C5568
		private void <<EMPTY_NAME>>(uint A_0, string A_1, string A_2, short A_3, bool A_4)
		{
			SentMsgStatusEventArgs sentMsgStatusEventArgs = new SentMsgStatusEventArgs(A_0, A_1, A_2, A_3, A_4);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SentMsgStatus", new object[]
			{
				sentMsgStatusEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x000C73A3 File Offset: 0x000C55A3
		private void <<EMPTY_NAME>>()
		{
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SimCardNoMemory", null, false, "项目", false);
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x000C73BD File Offset: 0x000C55BD
		private void <<EMPTY_NAME>>()
		{
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "SimCardNoMoney", null, false, "项目", false);
		}

		// Token: 0x04000C5C RID: 3164
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C5D RID: 3165
		private DateTime <<EMPTY_NAME>>;
	}
}
