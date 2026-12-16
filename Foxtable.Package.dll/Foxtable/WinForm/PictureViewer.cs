using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000520 RID: 1312
	[ComVisible(true)]
	public class PictureViewer : Control, O_OooOo0_
	{
		// Token: 0x060055F5 RID: 22005 RVA: 0x00222C61 File Offset: 0x00220E61
		internal PictureViewer(PictureViewer A_0) : base(A_0, ControlTypeEnum.PictureViewer)
		{
			this.O_O.0_O. = BooleanEnum.True;
			this.O0_o_.__. = BooleanEnum.False;
			this.O_O.0_O. = 21;
			this.oO.000o_oOO. = A_0;
		}

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x060055F6 RID: 22006 RVA: 0x00222C89 File Offset: 0x00220E89
		// (set) Token: 0x060055F7 RID: 22007 RVA: 0x00222C94 File Offset: 0x00220E94
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO.000o_oOO..DataBindings.Clear();
				this.oO.000o_oOO..ImageFiles = "";
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.PictureViewer, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO.000o_oOO..DataBindings.Add("ImageFiles", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("ImageFiles", value);
							if (binding != null)
							{
								this.oO.000o_oOO..DataBindings.Add(binding);
								if (this.oO.000o_oOO..DataBindings.Count > 0)
								{
									this.oO.000o_oOO..DataBindings[0].DataSourceUpdateMode = DataSourceUpdateMode.Never;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x060055F8 RID: 22008 RVA: 0x00222DA7 File Offset: 0x00220FA7
		// (set) Token: 0x060055F9 RID: 22009 RVA: 0x00222DB4 File Offset: 0x00220FB4
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.oO.000o_oOO..ReadOnly;
			}
			set
			{
				this.oO.000o_oOO..ReadOnly = value;
			}
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x060055FA RID: 22010 RVA: 0x00222DC2 File Offset: 0x00220FC2
		// (set) Token: 0x060055FB RID: 22011 RVA: 0x00222DD7 File Offset: 0x00220FD7
		public bool CommandVisible
		{
			get
			{
				return !this.oO.000o_oOO..SplitContainer.Panel2Collapsed;
			}
			set
			{
				this.oO.000o_oOO..SplitContainer.Panel2Collapsed = !value;
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x060055FC RID: 22012 RVA: 0x00222DED File Offset: 0x00220FED
		// (set) Token: 0x060055FD RID: 22013 RVA: 0x00222DFF File Offset: 0x00220FFF
		public bool OpenEnabled
		{
			get
			{
				return this.oO.000o_oOO..Open.Enabled;
			}
			set
			{
				this.oO.000o_oOO..Open.Enabled = value;
			}
		}

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x060055FE RID: 22014 RVA: 0x00222E12 File Offset: 0x00221012
		// (set) Token: 0x060055FF RID: 22015 RVA: 0x00222E22 File Offset: 0x00221022
		public bool AutoSize
		{
			get
			{
				return this.oO.000o_oOO..SizeMode == PictureBoxSizeMode.Zoom;
			}
			set
			{
				if (value)
				{
					this.oO.000o_oOO..SizeMode = PictureBoxSizeMode.Zoom;
					return;
				}
				this.oO.000o_oOO..SizeMode = PictureBoxSizeMode.AutoSize;
			}
		}

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x06005600 RID: 22016 RVA: 0x00222E40 File Offset: 0x00221040
		// (set) Token: 0x06005601 RID: 22017 RVA: 0x00222E52 File Offset: 0x00221052
		public override Color BackColor
		{
			get
			{
				return this.oO.000o_oOO..C1PictureBox1.BackColor;
			}
			set
			{
				this.oO.000o_oOO..C1PictureBox1.BackColor = value;
				this.oO.000o_oOO..Panel2.BackColor = value;
			}
		}

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x06005602 RID: 22018 RVA: 0x00222E76 File Offset: 0x00221076
		public string SelectedItem
		{
			get
			{
				return this.oO.000o_oOO..SelectedItem;
			}
		}

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x06005603 RID: 22019 RVA: 0x00222E83 File Offset: 0x00221083
		[o_00__("2286")]
		public Label AddCommand
		{
			get
			{
				return this.oO.000o_oOO..Add;
			}
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x06005604 RID: 22020 RVA: 0x00222E90 File Offset: 0x00221090
		[o_00__("2286")]
		public Label ClearCommand
		{
			get
			{
				return this.oO.000o_oOO..Clear;
			}
		}

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x06005605 RID: 22021 RVA: 0x00222E9D File Offset: 0x0022109D
		[o_00__("2286")]
		public Label DeleteCommand
		{
			get
			{
				return this.oO.000o_oOO..Delete;
			}
		}

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x06005606 RID: 22022 RVA: 0x00222EAA File Offset: 0x002210AA
		[o_00__("2286")]
		public Label OpenCommand
		{
			get
			{
				return this.oO.000o_oOO..Open;
			}
		}

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x06005607 RID: 22023 RVA: 0x00222EB7 File Offset: 0x002210B7
		[o_00__("2286")]
		public Label FullViewCommand
		{
			get
			{
				return this.oO.000o_oOO..Full;
			}
		}

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x06005608 RID: 22024 RVA: 0x00222EC4 File Offset: 0x002210C4
		[o_00__("2286")]
		public Label ManagerCommand
		{
			get
			{
				return this.oO.000o_oOO..Manager;
			}
		}

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x06005609 RID: 22025 RVA: 0x00222ED1 File Offset: 0x002210D1
		[o_00__("2286")]
		public Label SaveAsCommand
		{
			get
			{
				return this.oO.000o_oOO..SaveAs;
			}
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x0600560A RID: 22026 RVA: 0x00222EDE File Offset: 0x002210DE
		[o_00__("2286")]
		public Label StretchCommand
		{
			get
			{
				return this.oO.000o_oOO..Stretch;
			}
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x0600560B RID: 22027 RVA: 0x00222EEB File Offset: 0x002210EB
		[o_00__("2286")]
		public Label ConnectCommand
		{
			get
			{
				return this.oO.000o_oOO..lblConnect;
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x0600560C RID: 22028 RVA: 0x00222EF8 File Offset: 0x002210F8
		[o_00__("2286")]
		public Label UpdateCommand
		{
			get
			{
				return this.oO.000o_oOO..lblUpdate;
			}
		}

		// Token: 0x0600560D RID: 22029 RVA: 0x00222F05 File Offset: 0x00221105
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x0600560E RID: 22030 RVA: 0x00222F0E File Offset: 0x0022110E
		// (set) Token: 0x0600560F RID: 22031 RVA: 0x00222F1B File Offset: 0x0022111B
		public bool AutoDownload
		{
			get
			{
				return this.oO.000o_oOO..AutoDownLoad;
			}
			set
			{
				this.oO.000o_oOO..AutoDownLoad = value;
			}
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x06005610 RID: 22032 RVA: 0x00222F29 File Offset: 0x00221129
		// (set) Token: 0x06005611 RID: 22033 RVA: 0x00222F36 File Offset: 0x00221136
		public bool AutoUpdate
		{
			get
			{
				return this.oO.000o_oOO..AutoUpdate;
			}
			set
			{
				this.oO.000o_oOO..AutoUpdate = value;
			}
		}

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x06005612 RID: 22034 RVA: 0x00222F44 File Offset: 0x00221144
		// (set) Token: 0x06005613 RID: 22035 RVA: 0x00222F51 File Offset: 0x00221151
		[o_00__("2696")]
		public FTPClient FTPClient
		{
			get
			{
				return this.oO.000o_oOO..FTPclient;
			}
			set
			{
				this.oO.000o_oOO..FTPclient = value;
			}
		}

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x06005614 RID: 22036 RVA: 0x00222F5F File Offset: 0x0022115F
		// (set) Token: 0x06005615 RID: 22037 RVA: 0x00222F67 File Offset: 0x00221167
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Remote
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x06005616 RID: 22038 RVA: 0x00222F70 File Offset: 0x00221170
		// (set) Token: 0x06005617 RID: 22039 RVA: 0x00222F78 File Offset: 0x00221178
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Host
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x06005618 RID: 22040 RVA: 0x00222F81 File Offset: 0x00221181
		// (set) Token: 0x06005619 RID: 22041 RVA: 0x00222F89 File Offset: 0x00221189
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Account
		{
			get
			{
				return this.O0_o_.__.;
			}
			set
			{
				this.O0_o_.__. = value;
			}
		}

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x0600561A RID: 22042 RVA: 0x00222F92 File Offset: 0x00221192
		// (set) Token: 0x0600561B RID: 22043 RVA: 0x00222F9A File Offset: 0x0022119A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Password
		{
			get
			{
				return this.OO0_o.0O.;
			}
			set
			{
				this.OO0_o.0O. = value;
			}
		}

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x0600561C RID: 22044 RVA: 0x00222FA3 File Offset: 0x002211A3
		// (set) Token: 0x0600561D RID: 22045 RVA: 0x00222FAB File Offset: 0x002211AB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool UTF8
		{
			get
			{
				return this.oOOo0.0O.;
			}
			set
			{
				this.oOOo0.0O. = value;
			}
		}

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x0600561E RID: 22046 RVA: 0x00222FB4 File Offset: 0x002211B4
		// (set) Token: 0x0600561F RID: 22047 RVA: 0x00222FBC File Offset: 0x002211BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Port
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06005620 RID: 22048 RVA: 0x00222FC5 File Offset: 0x002211C5
		// (set) Token: 0x06005621 RID: 22049 RVA: 0x00222FCD File Offset: 0x002211CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string RootDir
		{
			get
			{
				return this.o_0.00O0.;
			}
			set
			{
				this.o_0.00O0. = value;
			}
		}

		// Token: 0x06005622 RID: 22050 RVA: 0x00222FD6 File Offset: 0x002211D6
		[o_00__("2699")]
		public void AddFile(string FileName)
		{
			this.oO.000o_oOO..O___Oo_Oo.o0.(FileName);
		}

		// Token: 0x06005623 RID: 22051 RVA: 0x00222FE5 File Offset: 0x002211E5
		[o_00__("2700")]
		public void DeleteFile(string FileName)
		{
			this.oO.000o_oOO..OO0o._00o_oOOo.(FileName);
		}

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06005624 RID: 22052 RVA: 0x00222FF3 File Offset: 0x002211F3
		// (set) Token: 0x06005625 RID: 22053 RVA: 0x00222FFB File Offset: 0x002211FB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FolderName
		{
			get
			{
				return this.O0o000o___.0.;
			}
			set
			{
				this.O0o000o___.0. = value;
			}
		}

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06005626 RID: 22054 RVA: 0x00223004 File Offset: 0x00221204
		// (set) Token: 0x06005627 RID: 22055 RVA: 0x0022300C File Offset: 0x0022120C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string SourceFolder
		{
			get
			{
				return this.Oo.oOOo__.;
			}
			set
			{
				this.Oo.oOOo__. = value;
			}
		}

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06005628 RID: 22056 RVA: 0x00223015 File Offset: 0x00221215
		// (set) Token: 0x06005629 RID: 22057 RVA: 0x0022301D File Offset: 0x0022121D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BooleanEnum AutoCopyAttachFile
		{
			get
			{
				return this.O_O.0_O.;
			}
			set
			{
				this.O_O.0_O. = value;
			}
		}

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x0600562A RID: 22058 RVA: 0x00223026 File Offset: 0x00221226
		// (set) Token: 0x0600562B RID: 22059 RVA: 0x0022302E File Offset: 0x0022122E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BooleanEnum AutoDeleteAttachFile
		{
			get
			{
				return this.O0_o_.__.;
			}
			set
			{
				this.O0_o_.__. = value;
			}
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x0600562C RID: 22060 RVA: 0x00223037 File Offset: 0x00221237
		// (set) Token: 0x0600562D RID: 22061 RVA: 0x0022303F File Offset: 0x0022123F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FileFilter
		{
			get
			{
				return this.o_.___000oO0O.;
			}
			set
			{
				this.o_.___000oO0O. = value;
			}
		}

		// Token: 0x0400222A RID: 8746
		private PictureViewer <<EMPTY_NAME>>;

		// Token: 0x0400222B RID: 8747
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400222C RID: 8748
		private string <<EMPTY_NAME>>;

		// Token: 0x0400222D RID: 8749
		private string <<EMPTY_NAME>>;

		// Token: 0x0400222E RID: 8750
		private string <<EMPTY_NAME>>;

		// Token: 0x0400222F RID: 8751
		private string <<EMPTY_NAME>>;

		// Token: 0x04002230 RID: 8752
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002231 RID: 8753
		private string <<EMPTY_NAME>>;

		// Token: 0x04002232 RID: 8754
		private string <<EMPTY_NAME>>;

		// Token: 0x04002233 RID: 8755
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04002234 RID: 8756
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04002235 RID: 8757
		private string <<EMPTY_NAME>>;

		// Token: 0x04002236 RID: 8758
		private int <<EMPTY_NAME>>;
	}
}
