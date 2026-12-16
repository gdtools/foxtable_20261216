using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using Foxtable.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;

namespace Foxtable
{
	// Token: 0x02000040 RID: 64
	[StandardModule]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ShareLibriay
	{
		// Token: 0x06000103 RID: 259
		[DllImport("user32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern int LockWindowUpdate(IntPtr hwnd);

		// Token: 0x06000104 RID: 260
		[DllImport("USER32.DLL")]
		private static extern int GetSystemMenu(int hwnd, int bRevert);

		// Token: 0x06000105 RID: 261
		[DllImport("USER32.DLL")]
		private static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

		// Token: 0x06000106 RID: 262
		[DllImport("Interop.ADOSC.dll")]
		private static extern int FindPort_2(int start, int in_data, int verf_data, StringBuilder OutPath);

		// Token: 0x06000107 RID: 263
		[DllImport("Interop.ADOSC.dll")]
		private static extern int GetID(ref int id_1, ref int id_2, string InPath);

		// Token: 0x06000108 RID: 264 RVA: 0x0000576D File Offset: 0x0000396D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static int RemoveXButton(int iHWND)
		{
			return ShareLibriay.RemoveMenu(ShareLibriay.GetSystemMenu(iHWND, 0), 6, 1024);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00005784 File Offset: 0x00003984
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string GetRandString(int length)
		{
			string text = Guid.NewGuid().ToString().Replace("-", "");
			while (text.Length < length)
			{
				text += Guid.NewGuid().ToString().Replace("-", "");
			}
			return Strings.Left(text, length);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000057F0 File Offset: 0x000039F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string ReplaceIgnoreCase(string Text, string OldValue, string NewValue)
		{
			string text = Text.ToLower();
			OldValue = OldValue.ToLower();
			for (int i = text.IndexOf(OldValue); i >= 0; i = Text.ToLower().IndexOf(OldValue, i + NewValue.Length))
			{
				if (i + OldValue.Length < Text.Length)
				{
					Text = Text.Substring(0, i) + NewValue + Text.Substring(i + OldValue.Length);
				}
				else
				{
					Text = Text.Substring(0, i) + NewValue;
				}
			}
			return Text;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005870 File Offset: 0x00003A70
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string ReplaceFiledIgnoreCase(string Text, string OldValue, string NewValue)
		{
			string text = Text.ToLower();
			string text2 = "([+-*/%=<>,";
			string text3 = ")]+-*/%=<>,";
			string[] array = new string[]
			{
				"like",
				"and",
				"or",
				"not"
			};
			string[] array2 = new string[]
			{
				"like",
				"in",
				"and",
				"or",
				"not"
			};
			OldValue = OldValue.ToLower();
			int i = text.IndexOf(OldValue);
			while (i > -1)
			{
				string text4 = "";
				string text5 = "";
				char c;
				if (i == 0)
				{
					c = '\0';
				}
				else
				{
					c = text.Substring(i - 1, 1)[0];
					int num = i - 1;
					while (text2.IndexOf(c) < 0)
					{
						text4 = (Conversions.ToString(c) + text4).Trim();
						num--;
						if (num < 0)
						{
							c = '\0';
							break;
						}
						c = text.Substring(num, 1)[0];
						if (text2.IndexOf(c) >= 0)
						{
							break;
						}
						if (Operators.CompareString(Conversions.ToString(c), " ", true) == 0 && Operators.CompareString(text4, "", true) > 0)
						{
							c = '\0';
							break;
						}
					}
				}
				char c2;
				if (i + OldValue.Length >= text.Length)
				{
					c2 = '\0';
				}
				else
				{
					c2 = text.Substring(i + OldValue.Length, 1)[0];
					int num2 = i + OldValue.Length;
					while (text3.IndexOf(c2) < 0)
					{
						text5 = (text5 + Conversions.ToString(c2)).Trim();
						num2++;
						if (num2 + OldValue.Length >= text.Length)
						{
							c2 = '\0';
							break;
						}
						c2 = text.Substring(num2, 1)[0];
						if (text3.IndexOf(c2) >= 0)
						{
							break;
						}
						if (Operators.CompareString(Conversions.ToString(c2), " ", true) == 0 && Operators.CompareString(text5, "", true) > 0)
						{
							c2 = '\0';
							break;
						}
					}
				}
				if ((c == '\0' || text2.IndexOf(c) >= 0) && (c2 == '\0' || text3.IndexOf(c2) >= 0) && (Operators.CompareString(text4, "", true) == 0 || Array.IndexOf<string>(array, text4.ToLower()) >= 0) && (Operators.CompareString(text5, "", true) == 0 || Array.IndexOf<string>(array2, text5.ToLower()) >= 0))
				{
					if (i + OldValue.Length < Text.Length)
					{
						Text = Text.Substring(0, i) + NewValue + Text.Substring(i + OldValue.Length);
					}
					else
					{
						Text = Text.Substring(0, i) + NewValue;
					}
					text = Text.ToLower();
					i = text.IndexOf(OldValue, i + NewValue.Length);
				}
				else
				{
					i = text.IndexOf(OldValue, i + OldValue.Length);
				}
			}
			return Text;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005B48 File Offset: 0x00003D48
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static string FileIdentify()
		{
			int num;
			int num2;
			if (ShareLibriay.PropertyIsReady() && ShareLibriay.GetID(ref num, ref num2, ShareLibriay.DataPort) == 0)
			{
				num = Math.Abs(num);
				num2 = Math.Abs(num2);
			}
			else
			{
				num = Math.Abs(Rand.Next());
				num2 = Math.Abs(Rand.Next());
			}
			num = num % ShareLibriay.longvalue + 1;
			num2 = num2 % ShareLibriay.longvalue + 1;
			string str = Strings.Format(num, ShareLibriay.strvalue);
			string str2 = Strings.Format(num2, ShareLibriay.strvalue);
			return str + str2;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00005BCD File Offset: 0x00003DCD
		internal static string ApplicationPath
		{
			get
			{
				return MyProject.Computer.FileSystem.GetParentPath(Application.ExecutablePath) + "\\";
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005BF0 File Offset: 0x00003DF0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void BuildHelpTree(TreeView Tree)
		{
			TextBox textBox = new TextBox();
			int num = 0;
			Tree.BeginUpdate();
			foreach (string file in new string[]
			{
				ShareLibriay.ApplicationPath + "foxtable.tre",
				ShareLibriay.ApplicationPath + "mobile.tre"
			})
			{
				TreeNode treeNode = null;
				TreeNode treeNode2 = null;
				textBox.Text = MyProject.Computer.FileSystem.ReadAllText(file, Encoding.Default);
				int num2 = textBox.Lines.Length - 1;
				for (int j = 0; j <= num2; j++)
				{
					string text = textBox.Lines[j];
					if (Operators.CompareString(text, "<UL>", true) == 0)
					{
						if (treeNode2 != null)
						{
							treeNode = treeNode2;
						}
						else
						{
							treeNode = null;
						}
						treeNode2 = null;
					}
					else if (Operators.CompareString(text, "</UL>", true) == 0)
					{
						if (treeNode != null)
						{
							treeNode = treeNode.Parent;
						}
						treeNode2 = null;
					}
					else
					{
						string[] array2 = text.TrimStart(new char[]
						{
							'<'
						}).Split(new char[]
						{
							'|'
						});
						TreeNode treeNode3 = new TreeNode();
						treeNode3.Text = array2[0];
						if (array2.Length >= 2)
						{
							if (num == 0)
							{
								treeNode3.Tag = array2[1];
							}
							else
							{
								treeNode3.Tag = "_" + array2[1];
							}
						}
						if (treeNode == null)
						{
							Tree.Nodes.Add(treeNode3);
						}
						else
						{
							treeNode.Nodes.Add(treeNode3);
						}
						treeNode2 = treeNode3;
					}
				}
				num++;
			}
			Tree.EndUpdate();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005D7C File Offset: 0x00003F7C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool PropertyIsReady()
		{
			StringBuilder stringBuilder = new StringBuilder("", 260);
			bool result;
			if (ShareLibriay.FindPort_2(0, 168, 1016130806, stringBuilder) == 0)
			{
				ShareLibriay.DataPort = stringBuilder.ToString();
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005DC0 File Offset: 0x00003FC0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void SetListGrid(C1FlexGrid Grid)
		{
			Grid.SelectionMode = SelectionModeEnum.Row;
			Grid.FocusRect = FocusRectEnum.None;
			Grid.Styles.Focus.MergeWith(Grid.Styles.Highlight);
			Grid.VisualStyle = VisualStyle.System;
			Grid.Styles.Fixed.TextAlign = TextAlignEnum.CenterCenter;
			Grid.Rows.Count = 1;
			Grid.Styles.EmptyArea.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
			Grid.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00005E37 File Offset: 0x00004037
		public static Network Network
		{
			get
			{
				return MyProject.Computer.Network;
			}
		}

		// Token: 0x040001A0 RID: 416
		private static string DataPort;

		// Token: 0x040001A1 RID: 417
		private static int longvalue = 99999999;

		// Token: 0x040001A2 RID: 418
		private static string strvalue = "00000000";
	}
}
