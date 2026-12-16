using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000117 RID: 279
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class OpenFileDialogForjs
	{
		// Token: 0x06000DE6 RID: 3558 RVA: 0x0006098A File Offset: 0x0005EB8A
		public OpenFileDialogForjs(WebViewer A_0)
		{
			this.O.0O_OO_o_OO_. = null;
			this.O.0O_OO_o_OO_. = null;
			this.OOo._o. = 0;
			this.O.0O_OO_o_OO_. = false;
			this.O.0O_OO_o_OO_. = A_0;
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x000609B5 File Offset: 0x0005EBB5
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x000609BD File Offset: 0x0005EBBD
		public string CallBack { get; set; }

		// Token: 0x06000DE9 RID: 3561 RVA: 0x000609C8 File Offset: 0x0005EBC8
		public void ShowDialog()
		{
			OpenFileDialogForjs.oooOoO oooOoO = default(OpenFileDialogForjs.oooOoO);
			oooOoO.OO0OO.____. = this;
			oooOoO.OO0OO.____. = -1;
			oooOoO.OO0OO.____. = AsyncVoidMethodBuilder.Create();
			oooOoO.OO0OO.____..Start<OpenFileDialogForjs.oooOoO>(ref oooOoO);
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00060A07 File Offset: 0x0005EC07
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x00060A0F File Offset: 0x0005EC0F
		public string Title
		{
			get
			{
				return this.O0o00.OOOo_O0O.;
			}
			set
			{
				this.O0o00.OOOo_O0O. = value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00060A18 File Offset: 0x0005EC18
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x00060A20 File Offset: 0x0005EC20
		public string InitialDirectory
		{
			get
			{
				return this.O0.0_oooO0___.;
			}
			set
			{
				this.O0.0_oooO0___. = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00060A29 File Offset: 0x0005EC29
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x00060A31 File Offset: 0x0005EC31
		public string FileName
		{
			get
			{
				return this.oo0_.0O__O.;
			}
			set
			{
				this.oo0_.0O__O. = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00060A3A File Offset: 0x0005EC3A
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x00060A42 File Offset: 0x0005EC42
		public string[] FileNames
		{
			get
			{
				return this.OOo._o.;
			}
			private set
			{
				this.OOo._o. = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00060A4B File Offset: 0x0005EC4B
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00060A53 File Offset: 0x0005EC53
		public string Filter
		{
			get
			{
				return this.O00OOO_.oO0o_0.;
			}
			set
			{
				this.O00OOO_.oO0o_0. = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00060A5C File Offset: 0x0005EC5C
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x00060A64 File Offset: 0x0005EC64
		public int FilterIndex
		{
			get
			{
				return this.OOo._o.;
			}
			set
			{
				this.OOo._o. = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00060A6D File Offset: 0x0005EC6D
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x00060A75 File Offset: 0x0005EC75
		public bool MultiSelect
		{
			get
			{
				return this.O.0O_OO_o_OO_.;
			}
			set
			{
				this.O.0O_OO_o_OO_. = value;
			}
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x00060A80 File Offset: 0x0005EC80
		[CompilerGenerated]
		private void <<EMPTY_NAME>>()
		{
			OpenFileDialogForjs.OO_0 oo_ = new OpenFileDialogForjs.OO_0(oo_);
			oo_.O.0O_OO_o_OO_. = this;
			oo_.O.0O_OO_o_OO_. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(oo_.O.0O_OO_o_OO_.));
			}
		}

		// Token: 0x0400056A RID: 1386
		internal OpenFileDialog <<EMPTY_NAME>>;

		// Token: 0x0400056B RID: 1387
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x0400056C RID: 1388
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400056D RID: 1389
		private string <<EMPTY_NAME>>;

		// Token: 0x0400056E RID: 1390
		private string <<EMPTY_NAME>>;

		// Token: 0x0400056F RID: 1391
		private string <<EMPTY_NAME>>;

		// Token: 0x04000570 RID: 1392
		private string[] <<EMPTY_NAME>>;

		// Token: 0x04000571 RID: 1393
		private string <<EMPTY_NAME>>;

		// Token: 0x04000572 RID: 1394
		private int <<EMPTY_NAME>>;

		// Token: 0x04000573 RID: 1395
		private bool <<EMPTY_NAME>>;

		// Token: 0x02000118 RID: 280
		[CompilerGenerated]
		internal sealed class OO_0
		{
			// Token: 0x06000DF9 RID: 3577 RVA: 0x00060AC0 File Offset: 0x0005ECC0
			public OO_0(OpenFileDialogForjs.OO_0 A_0)
			{
				if (A_0 != null)
				{
					this.O.0O_OO_o_OO_. = A_0.O.0O_OO_o_OO_.;
				}
			}

			// Token: 0x06000DFA RID: 3578 RVA: 0x00060AD8 File Offset: 0x0005ECD8
			internal void <<EMPTY_NAME>>()
			{
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_. = new OpenFileDialog();
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..Filter))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Filter = this.O.0O_OO_o_OO_..Filter;
				}
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..FileName))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FileName = this.O.0O_OO_o_OO_..FileName;
				}
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..Title))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Title = this.O.0O_OO_o_OO_..Title;
				}
				if (!string.IsNullOrEmpty(this.O.0O_OO_o_OO_..InitialDirectory))
				{
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..InitialDirectory = this.O.0O_OO_o_OO_..InitialDirectory;
				}
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Multiselect = this.O.0O_OO_o_OO_..MultiSelect;
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FilterIndex = this.O.0O_OO_o_OO_..FilterIndex;
				this.O.0O_OO_o_OO_. = this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..ShowDialog(OO_00oOO.BaseMainForm);
				if (this.O.0O_OO_o_OO_. == DialogResult.OK && Operators.CompareString(this.O.0O_OO_o_OO_..CallBack, "", true) > 0)
				{
					this.O.0O_OO_o_OO_..FileName = JsonConvert.ToString(this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FileName);
					List<string> list = new List<string>();
					foreach (string value in this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..FileNames)
					{
						list.Add(JsonConvert.ToString(value));
					}
					this.O.0O_OO_o_OO_..FileNames = list.ToArray();
					string script = string.Format("{0}({1})", this.O.0O_OO_o_OO_..CallBack, this.O.0O_OO_o_OO_..FileName);
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..ExecuteScriptAsync(script);
				}
				else if (Operators.CompareString(this.O.0O_OO_o_OO_..CallBack, "", true) > 0)
				{
					string script2 = string.Format("{0}()", this.O.0O_OO_o_OO_..CallBack);
					this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..ExecuteScriptAsync(script2);
				}
				this.O.0O_OO_o_OO_..O.0O_OO_o_OO_..Dispose();
			}

			// Token: 0x04000574 RID: 1396
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x04000575 RID: 1397
			public OpenFileDialogForjs <<EMPTY_NAME>>;
		}
	}
}
