using System;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ActiproSoftware.Text.Implementation;
using ActiproSoftware.UI.WinForms.Controls.SyntaxEditor;
using ActiproSoftware.UI.WinForms.Controls.SyntaxEditor.EditActions;

namespace Foxtable
{
	// Token: 0x02000075 RID: 117
	internal class O__OO_OOO_ : UserControl
	{
		// Token: 0x06000434 RID: 1076 RVA: 0x00019736 File Offset: 0x00017936
		[CompilerGenerated]
		private virtual SyntaxEditor <<EMPTY_NAME>>()
		{
			return this.O_0.0OO___o.;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00019740 File Offset: 0x00017940
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(SyntaxEditor A_0)
		{
			EventHandler<SyntaxEditorMenuEventArgs> value = new EventHandler<SyntaxEditorMenuEventArgs>(this.oooO_oo_._Oo.);
			SyntaxEditor o_0.0OO___o. = this.O_0.0OO___o.;
			if (o_0.0OO___o. != null)
			{
				o_0.0OO___o..MenuRequested -= value;
			}
			this.O_0.0OO___o. = A_0;
			o_0.0OO___o. = this.O_0.0OO___o.;
			if (o_0.0OO___o. != null)
			{
				o_0.0OO___o..MenuRequested += value;
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00019783 File Offset: 0x00017983
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.O_0.0OO___o.;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001978B File Offset: 0x0001798B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.O_0.0OO___o. = A_0;
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00019794 File Offset: 0x00017994
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.O_0.0OO___o.;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000197A8 File Offset: 0x000179A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oOo_0.0___.);
				ToolStripMenuItem o_0.0OO___o. = this.O_0.0OO___o.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_62;
					case 2:
						if (true)
						{
						}
						if (o_0.0OO___o. != null)
						{
							num = 3;
							continue;
						}
						goto IL_62;
					case 3:
						o_0.0OO___o..Click -= value;
						num = 1;
						continue;
					case 4:
						if (o_0.0OO___o. != null)
						{
							num = 5;
							continue;
						}
						return;
					case 5:
						o_0.0OO___o..Click += value;
						num = 0;
						continue;
					}
					break;
					IL_62:
					this.O_0.0OO___o. = A_0;
					o_0.0OO___o. = this.O_0.0OO___o.;
					num = 4;
				}
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00019854 File Offset: 0x00017A54
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.Ooo_o_OOo.0o0O.;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00019868 File Offset: 0x00017A68
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oO000o.OO.);
				ToolStripMenuItem ooo_o_OOo.0o0O. = this.Ooo_o_OOo.0o0O.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (ooo_o_OOo.0o0O. != null)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						if (ooo_o_OOo.0o0O. != null)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_62;
					case 3:
						ooo_o_OOo.0o0O..Click -= value;
						num = 4;
						continue;
					case 4:
						goto IL_62;
					case 5:
						ooo_o_OOo.0o0O..Click += value;
						num = 0;
						continue;
					}
					break;
					IL_62:
					this.Ooo_o_OOo.0o0O. = A_0;
					ooo_o_OOo.0o0O. = this.Ooo_o_OOo.0o0O.;
					num = 1;
				}
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00019914 File Offset: 0x00017B14
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oo00o.oO.;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00019928 File Offset: 0x00017B28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O0O.O_o.);
				ToolStripMenuItem toolStripMenuItem = this.oo00o.oO.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					case 1:
						if (toolStripMenuItem != null)
						{
							num = 4;
							continue;
						}
						goto IL_5A;
					case 2:
						if (toolStripMenuItem != null)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						if (true)
						{
						}
						toolStripMenuItem.Click -= value;
						num = 5;
						continue;
					case 5:
						goto IL_5A;
					}
					break;
					IL_5A:
					this.oo00o.oO. = A_0;
					toolStripMenuItem = this.oo00o.oO.;
					num = 2;
				}
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000199D0 File Offset: 0x00017BD0
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OO___o.Oo_.;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000199E4 File Offset: 0x00017BE4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.O0o_.00_.);
				ToolStripMenuItem oo___o.Oo_. = this.OO___o.Oo_.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (oo___o.Oo_. != null)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						goto IL_5A;
					case 2:
						if (oo___o.Oo_. != null)
						{
							num = 5;
							continue;
						}
						goto IL_5A;
					case 3:
						oo___o.Oo_..Click += value;
						num = 4;
						continue;
					case 4:
						return;
					case 5:
						if (true)
						{
						}
						oo___o.Oo_..Click -= value;
						num = 1;
						continue;
					}
					break;
					IL_5A:
					this.OO___o.Oo_. = A_0;
					oo___o.Oo_. = this.OO___o.Oo_.;
					num = 0;
				}
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00019A8C File Offset: 0x00017C8C
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OO00o0.0__oo0.;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00019AA0 File Offset: 0x00017CA0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.Oo0oO.00_o00.);
				ToolStripMenuItem oo00o0.0__oo0. = this.OO00o0.0__oo0.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						oo00o0.0__oo0..Click -= value;
						num = 5;
						continue;
					case 1:
						if (true)
						{
						}
						if (oo00o0.0__oo0. != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						oo00o0.0__oo0..Click += value;
						num = 3;
						continue;
					case 3:
						return;
					case 4:
						if (oo00o0.0__oo0. != null)
						{
							num = 0;
							continue;
						}
						goto IL_5A;
					case 5:
						goto IL_5A;
					}
					break;
					IL_5A:
					this.OO00o0.0__oo0. = A_0;
					oo00o0.0__oo0. = this.OO00o0.0__oo0.;
					num = 1;
				}
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00019B4C File Offset: 0x00017D4C
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oo0o.o0OO0o_oO.;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00019B60 File Offset: 0x00017D60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.o_O0o.o0.);
				ToolStripMenuItem toolStripMenuItem = this.oo0o.o0OO0o_oO.;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						if (toolStripMenuItem != null)
						{
							if (true)
							{
							}
							num = 5;
							continue;
						}
						goto IL_62;
					case 2:
						toolStripMenuItem.Click += value;
						num = 3;
						continue;
					case 3:
						return;
					case 4:
						goto IL_62;
					case 5:
						toolStripMenuItem.Click -= value;
						num = 4;
						continue;
					}
					break;
					IL_62:
					this.oo0o.o0OO0o_oO. = A_0;
					toolStripMenuItem = this.oo0o.o0OO0o_oO.;
					num = 0;
				}
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00019C0C File Offset: 0x00017E0C
		public O__OO_OOO_()
		{
			this.oooO_oo_._Oo.(new SyntaxEditor());
			this.O.0_OO0O00.().WordWrapMode = WordWrapMode.Word;
			this.O.0_OO0O00.().CanSplitHorizontally = false;
			this.O.0_OO0O00.().AreLineModificationMarksVisible = false;
			this.O.0_OO0O00.().IsLineNumberMarginVisible = false;
			this.O.0_OO0O00.().AreIndentationGuidesVisible = false;
			this.O.0_OO0O00.().AreColumnGuidesVisible = false;
			this.O.0_OO0O00.().IsIndicatorMarginVisible = false;
			this.O.0_OO0O00.().HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
			this.O.0_OO0O00.().IsOutliningMarginVisible = false;
			this.O.0_OO0O00.().LineNumberMarginMinWidth = 0;
			this.O.0_OO0O00.().Font = new Font("新宋体", 10f);
			this.O.0_OO0O00.().PrintSettings.AreColumnGuidesVisible = false;
			this.O.0_OO0O00.();
			base.Controls.Add(this.O.0_OO0O00.());
			this.O.0_OO0O00.().Dock = DockStyle.Fill;
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00019CF0 File Offset: 0x00017EF0
		internal void <<EMPTY_NAME>>()
		{
			SyntaxLanguageDefinitionSerializer syntaxLanguageDefinitionSerializer = new SyntaxLanguageDefinitionSerializer();
			using (FileStream fileStream = File.OpenRead(O00O0_oo_.Ooo_Oo.O0ooO.() + "Sql.langdef"))
			{
				this.O.0_OO0O00.().Document.Language = syntaxLanguageDefinitionSerializer.LoadFromStream(fileStream);
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00019D4C File Offset: 0x00017F4C
		private void <<EMPTY_NAME>>()
		{
			this.oooO_oo_._Oo.(new ContextMenuStrip());
			this.oO_._00__.(new ToolStripMenuItem());
			this.OoOOO.0_O0.(new ToolStripMenuItem());
			this.O0o_.00_.(new ToolStripMenuItem());
			this.ooO_0_o___o.0o.(new ToolStripMenuItem());
			this.o.oOOo_OoO.(new ToolStripMenuItem());
			this.oooO_oo_._Oo.(new ToolStripMenuItem());
			this.O.0_OO0O00.().Items.AddRange(new ToolStripItem[]
			{
				this.oO000o.OO.(),
				this.o_0O._O_O_o.(),
				this.oOO0.__.(),
				new ToolStripSeparator(),
				this.Oo0oO.00_o00.(),
				this.o_O0o.o0.(),
				this.oO_._00__.()
			});
			this.O.0_OO0O00.().Name = "ContextMenuStrip1";
			this.O.0_OO0O00.().Size = new Size(170, 192);
			this.oO000o.OO.().Name = "CopyMenuItem";
			this.oO000o.OO.().Size = new Size(180, 22);
			this.oO000o.OO.().Text = "复制(&C)";
			this.o_0O._O_O_o.().Name = "CutMenuItem";
			this.o_0O._O_O_o.().Size = new Size(180, 22);
			this.o_0O._O_O_o.().Text = "剪切(&T)";
			this.oOO0.__.().Name = "PasteMenuItem";
			this.oOO0.__.().Size = new Size(180, 22);
			this.oOO0.__.().Text = "粘贴(&P)";
			this.Oo0oO.00_o00.().Name = "UndoMenuItem";
			this.Oo0oO.00_o00.().Size = new Size(180, 22);
			this.Oo0oO.00_o00.().Text = "撤销(&U)";
			this.o_O0o.o0.().Name = "RedoMenuItem";
			this.o_O0o.o0.().Size = new Size(180, 22);
			this.o_O0o.o0.().Text = "重复(&R)";
			this.oO_._00__.().Name = "SelectAllMenuItem";
			this.oO_._00__.().Size = new Size(180, 22);
			this.oO_._00__.().Text = "全选(&A)";
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00019F6E File Offset: 0x0001816E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0_OO0O00.().ActiveView.CopyToClipboard();
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00019F80 File Offset: 0x00018180
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0_OO0O00.().ActiveView.CutToClipboard();
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00019F92 File Offset: 0x00018192
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0_OO0O00.().ActiveView.PasteFromClipboard();
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00019FA4 File Offset: 0x000181A4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0_OO0O00.().ActiveView.ExecuteEditAction(new RedoAction());
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00019FBC File Offset: 0x000181BC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0_OO0O00.().ActiveView.ExecuteEditAction(new UndoAction());
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00019FD4 File Offset: 0x000181D4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0_OO0O00.().ActiveView.ExecuteEditAction(new SelectAllAction());
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00019FEC File Offset: 0x000181EC
		private void <<EMPTY_NAME>>(object A_0, SyntaxEditorMenuEventArgs A_1)
		{
			A_1.Menu = this.O.0_OO0O00.();
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00019FFA File Offset: 0x000181FA
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0001A007 File Offset: 0x00018207
		public virtual string Text
		{
			get
			{
				return this.O.0_OO0O00.().Text;
			}
			set
			{
				this.O.0_OO0O00.().Text = value;
			}
		}

		// Token: 0x0400011E RID: 286
		[CompilerGenerated]
		private SyntaxEditor <<EMPTY_NAME>>;

		// Token: 0x0400011F RID: 287
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04000120 RID: 288
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000121 RID: 289
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000122 RID: 290
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000123 RID: 291
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000124 RID: 292
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000125 RID: 293
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;
	}
}
