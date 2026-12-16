using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200052A RID: 1322
	[ComVisible(true)]
	public class TreeView : Control
	{
		// Token: 0x06005713 RID: 22291 RVA: 0x002245DD File Offset: 0x002227DD
		public TreeView(TreeView A_0) : base(A_0, ControlTypeEnum.TreeView)
		{
			this.OO_0._0_oO. = A_0;
			A_0.ShowNodeToolTips = true;
			A_0.HideSelection = false;
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x06005714 RID: 22292 RVA: 0x002245FD File Offset: 0x002227FD
		// (set) Token: 0x06005715 RID: 22293 RVA: 0x0022460A File Offset: 0x0022280A
		[o_00__("1286")]
		public bool CheckBoxes
		{
			get
			{
				return this.OO_0._0_oO..CheckBoxes;
			}
			set
			{
				this.OO_0._0_oO..CheckBoxes = value;
				if (value)
				{
					this.ItemHeight = Math.Max(16, this.ItemHeight);
				}
			}
		}

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x06005716 RID: 22294 RVA: 0x0022462E File Offset: 0x0022282E
		// (set) Token: 0x06005717 RID: 22295 RVA: 0x0022463B File Offset: 0x0022283B
		public bool ShowPlusMinus
		{
			get
			{
				return this.OO_0._0_oO..ShowPlusMinus;
			}
			set
			{
				this.OO_0._0_oO..ShowPlusMinus = value;
			}
		}

		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x06005718 RID: 22296 RVA: 0x00224649 File Offset: 0x00222849
		// (set) Token: 0x06005719 RID: 22297 RVA: 0x00224656 File Offset: 0x00222856
		public bool ShowLines
		{
			get
			{
				return this.OO_0._0_oO..ShowLines;
			}
			set
			{
				this.OO_0._0_oO..ShowLines = value;
			}
		}

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x0600571A RID: 22298 RVA: 0x00224664 File Offset: 0x00222864
		// (set) Token: 0x0600571B RID: 22299 RVA: 0x00224671 File Offset: 0x00222871
		public int ItemHeight
		{
			get
			{
				return this.OO_0._0_oO..ItemHeight;
			}
			set
			{
				if (value > 0)
				{
					this.OO_0._0_oO..ItemHeight = value;
					return;
				}
				this.OO_0._0_oO..ItemHeight = (int)Math.Ceiling((double)this.OO_0._0_oO..Font.Size * 1.5);
			}
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x0600571C RID: 22300 RVA: 0x002246B0 File Offset: 0x002228B0
		// (set) Token: 0x0600571D RID: 22301 RVA: 0x002246B8 File Offset: 0x002228B8
		public string ImageFile
		{
			get
			{
				return this.OO_0._0_oO.;
			}
			set
			{
				this.OO_0._0_oO. = value;
				this.SetImageKey();
			}
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x0600571E RID: 22302 RVA: 0x002246C7 File Offset: 0x002228C7
		// (set) Token: 0x0600571F RID: 22303 RVA: 0x002246CF File Offset: 0x002228CF
		public string SelectedImageFile
		{
			get
			{
				return this.OoO.O0_0_O_O_.;
			}
			set
			{
				this.OoO.O0_0_O_O_. = value;
				this.SetImageKey();
			}
		}

		// Token: 0x06005720 RID: 22304 RVA: 0x002246E0 File Offset: 0x002228E0
		private void SetImageKey()
		{
			if (Operators.CompareString(this.ImageFile, "", true) <= 0 && Operators.CompareString(this.SelectedImageFile, "", true) <= 0)
			{
				this.OO_0._0_oO..ImageKey = string.Empty;
				this.OO_0._0_oO..SelectedImageKey = string.Empty;
				return;
			}
			ImageList imageList;
			if (this.OO_0._0_oO..ImageList == null)
			{
				imageList = new ImageList();
				this.OO_0._0_oO..ImageList = imageList;
			}
			else
			{
				imageList = this.OO_0._0_oO..ImageList;
			}
			if (Operators.CompareString(this.ImageFile, "", true) > 0 && !imageList.Images.Keys.Contains(this.ImageFile))
			{
				Image image = OO_00oOO.GetImage(this.ImageFile);
				if (image != null)
				{
					imageList.Images.Add(this.ImageFile, image);
				}
			}
			if (Operators.CompareString(this.SelectedImageFile, "", true) > 0 && !imageList.Images.Keys.Contains(this.SelectedImageFile))
			{
				Image image2 = OO_00oOO.GetImage(this.SelectedImageFile);
				if (image2 != null)
				{
					imageList.Images.Add(this.SelectedImageFile, image2);
				}
			}
			if (Operators.CompareString(this.ImageFile, "", true) > 0)
			{
				this.OO_0._0_oO..ImageKey = this.ImageFile;
			}
			else if (Operators.CompareString(this.SelectedImageFile, "", true) > 0)
			{
				this.OO_0._0_oO..ImageKey = this.SelectedImageFile;
			}
			else
			{
				this.OO_0._0_oO..ImageKey = string.Empty;
			}
			if (Operators.CompareString(this.SelectedImageFile, "", true) > 0)
			{
				this.OO_0._0_oO..SelectedImageKey = this.SelectedImageFile;
				return;
			}
			if (Operators.CompareString(this.ImageFile, "", true) > 0)
			{
				this.OO_0._0_oO..SelectedImageKey = this.ImageFile;
				return;
			}
			this.OO_0._0_oO..SelectedImageKey = string.Empty;
		}

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x06005721 RID: 22305 RVA: 0x002248B9 File Offset: 0x00222AB9
		// (set) Token: 0x06005722 RID: 22306 RVA: 0x002248BC File Offset: 0x00222ABC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string NodesSettingString
		{
			get
			{
				return null;
			}
			set
			{
				if (Operators.CompareString(value, "", true) != 0)
				{
					string[] array = value.Split(new char[]
					{
						'\f'
					});
					TreeNodeCollection nodes = this.OO_0._0_oO..Nodes;
					oOOoO_ oOOoO_ = null;
					this.OO_0._0_oO..BeginUpdate();
					foreach (string text in array)
					{
						if (Operators.CompareString(text, "Inner", true) == 0)
						{
							nodes = oOOoO_.Nodes;
						}
						else if (Operators.CompareString(text, "Outer", true) == 0)
						{
							if (nodes[0].Parent.Parent == null)
							{
								nodes = this.OO_0._0_oO..Nodes;
							}
							else
							{
								nodes = nodes[0].Parent.Parent.Nodes;
							}
						}
						else
						{
							oOOoO_ = new oOOoO_();
							nodes.Add(oOOoO_);
							O__OO0__O.oO_OO0.OOoOO.(new CustomTreeNodeProperty(oOOoO_), text, '\t');
						}
					}
					this.OO_0._0_oO..EndUpdate();
				}
			}
		}

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x06005723 RID: 22307 RVA: 0x002249A8 File Offset: 0x00222BA8
		[o_00__("0887")]
		public TreeNodes Nodes
		{
			get
			{
				if (this.a == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref this.a, new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(this.a, ref flag);
					if (this.a.State == 0)
					{
						this.a.State = 2;
						this.a = null;
					}
					else if (this.a.State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					this.a.State = 1;
					if (flag)
					{
						Monitor.Exit(this.a);
					}
				}
				if (this.a == null)
				{
					this.a = new TreeNodes(this.OO_0._0_oO..Nodes);
				}
				return this.a;
			}
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x06005724 RID: 22308 RVA: 0x00224A68 File Offset: 0x00222C68
		// (set) Token: 0x06005725 RID: 22309 RVA: 0x00224A9D File Offset: 0x00222C9D
		[o_00__("0884")]
		public TreeNode SelectedNode
		{
			get
			{
				TreeNode result;
				if (this.OO_0._0_oO..SelectedNode != null)
				{
					result = new TreeNode((oOOoO_)this.OO_0._0_oO..SelectedNode);
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.OO_0._0_oO..SelectedNode = null;
					return;
				}
				this.OO_0._0_oO..SelectedNode = value.BaseNode;
			}
		}

		// Token: 0x06005726 RID: 22310 RVA: 0x00224AC0 File Offset: 0x00222CC0
		public void CollapseAll()
		{
			this.OO_0._0_oO..CollapseAll();
		}

		// Token: 0x06005727 RID: 22311 RVA: 0x00224ACD File Offset: 0x00222CCD
		public void ExpandAll()
		{
			this.OO_0._0_oO..ExpandAll();
		}

		// Token: 0x06005728 RID: 22312 RVA: 0x00224ADA File Offset: 0x00222CDA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildDataTree2(string DataTable, string RowFilter, string RowSort, params string[] Columns)
		{
			this.BuildDataTree2(OO_00oOO.DataTables[DataTable], RowFilter, RowSort, Columns);
		}

		// Token: 0x06005729 RID: 22313 RVA: 0x00224AF1 File Offset: 0x00222CF1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildDataTree2(DataTable DataTable, string RowFilter, string RowSort, params string[] Columns)
		{
			O_0_OoOoO.o0O0Oo_O.oOO0.(this.OO_0._0_oO., DataTable.BaseTable, RowFilter, RowSort, "", string.Join("|", Columns), true);
		}

		// Token: 0x0600572A RID: 22314 RVA: 0x00224B18 File Offset: 0x00222D18
		public void BuildDataTree(string DataTable, string RowFilter, params string[] Columns)
		{
			if (OO_00oOO.DataTables.Contains(DataTable))
			{
				this.BuildDataTree2(OO_00oOO.DataTables[DataTable], RowFilter, "", Columns);
			}
		}

		// Token: 0x0600572B RID: 22315 RVA: 0x00224B3F File Offset: 0x00222D3F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildDataTree(DataTable DataTable, string RowFilter, params string[] Columns)
		{
			this.BuildDataTree2(DataTable, RowFilter, "", Columns);
		}

		// Token: 0x0600572C RID: 22316 RVA: 0x00224B4F File Offset: 0x00222D4F
		[o_00__("0893")]
		public void BuildTree(DataTable DataTable, string ColumnNames, string Filter = "", string Sort = "")
		{
			O_0_OoOoO.o0O0Oo_O.oOO0.(this.OO_0._0_oO., DataTable.BaseTable, Filter, Sort, "", ColumnNames, true);
		}

		// Token: 0x0600572D RID: 22317 RVA: 0x00224B6C File Offset: 0x00222D6C
		[o_00__("0893")]
		public void BuildTree(string DataTableName, string ColumnNames, string Filter = "", string Sort = "")
		{
			string[] columns = ColumnNames.Split(new char[]
			{
				'|'
			});
			this.BuildDataTree2(DataTableName, Filter, Sort, columns);
		}

		// Token: 0x0600572E RID: 22318 RVA: 0x00224B96 File Offset: 0x00222D96
		[o_00__("1969")]
		public void CreateTree(DataTable DataTable, string Column, string Separator = "\\", string Filter = "", string Sort = "")
		{
			this.CreateDataTree(DataTable.BaseTable, Column, Separator, Filter, Sort, "", "");
		}

		// Token: 0x0600572F RID: 22319 RVA: 0x00224BB4 File Offset: 0x00222DB4
		[o_00__("2621")]
		public void GenerateTree(DataTable DataTable, string Column, string CaptionColumn, string Separator = "\\", string Filter = "", string Sort = "")
		{
			this.CreateDataTree(DataTable.BaseTable, Column, Separator, Filter, Sort, CaptionColumn, "");
		}

		// Token: 0x06005730 RID: 22320 RVA: 0x00224BCF File Offset: 0x00222DCF
		[o_00__("2621")]
		public void GenerateTree(string DataTableName, string Column, string CaptionColumn, string Separator = "\\", string Filter = "", string Sort = "")
		{
			this.CreateDataTree(OO_00oOO.DataTables[DataTableName].BaseTable, Column, Separator, Filter, Sort, CaptionColumn, "");
		}

		// Token: 0x06005731 RID: 22321 RVA: 0x00224BF4 File Offset: 0x00222DF4
		[o_00__("1969")]
		public void CreateTree(string DataTableName, string Column, string Separator = "\\", string Filter = "", string Sort = "")
		{
			this.CreateDataTree(OO_00oOO.DataTables[DataTableName].BaseTable, Column, Separator, Filter, Sort, "", "");
		}

		// Token: 0x06005732 RID: 22322 RVA: 0x00224C1C File Offset: 0x00222E1C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void CreateDataTree(string DataTablename, string Column, string Separator = "\\", string Filter = "", string Sort = "")
		{
			this.CreateDataTree(OO_00oOO.DataTables[DataTablename].BaseTable, Column, Separator, Filter, Sort, "", "");
		}

		// Token: 0x06005733 RID: 22323 RVA: 0x00224C44 File Offset: 0x00222E44
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void CreateDataTree(DataTable DataTable, string Column, string Separator = "\\", string Filter = "", string Sort = "", string CaptionColumn = "", string SourceCols = "")
		{
			int num;
			int num8;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(Sort, "", true) != 0)
				{
					goto IL_1F;
				}
				IL_18:
				num2 = 3;
				Sort = Column;
				goto IL_24;
				IL_1F:
				num2 = 5;
				bool flag = true;
				IL_24:
				num2 = 6;
				if (Operators.CompareString(Filter, "", true) <= 0)
				{
					goto IL_4E;
				}
				IL_36:
				num2 = 7;
				Filter = Filter + " And [" + Column + "] IS NOT NULL";
				goto IL_63;
				IL_4E:
				num2 = 9;
				Filter = "[" + Column + "] IS NOT NULL";
				IL_63:
				num2 = 10;
				if (Operators.CompareString(Separator, "", true) != 0)
				{
					goto IL_7E;
				}
				IL_74:
				num2 = 11;
				Separator = "\\";
				IL_7E:
				num2 = 12;
				string pathSeparator = this.OO_0._0_oO..PathSeparator;
				IL_8E:
				num2 = 13;
				DataRow[] array = DataTable.Select(Filter, Sort);
				IL_9D:
				num2 = 14;
				List<string> list = new List<string>();
				IL_A7:
				num2 = 15;
				this.OO_0._0_oO..BeginUpdate();
				IL_B5:
				num2 = 16;
				this.OO_0._0_oO..Nodes.Clear();
				IL_C8:
				num2 = 17;
				TreeNode treeNode = null;
				IL_CE:
				num2 = 18;
				Dictionary<string, DataRow> dictionary = new Dictionary<string, DataRow>();
				IL_D8:
				num2 = 19;
				if (SourceCols != null)
				{
					goto IL_E9;
				}
				IL_DF:
				num2 = 20;
				SourceCols = "";
				IL_E9:
				num2 = 21;
				string[] array2 = SourceCols.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_101:
				num2 = 22;
				foreach (string text in array2)
				{
					IL_114:
					num2 = 23;
					if (!DataTable.Columns.Contains(text))
					{
						IL_126:
						num2 = 24;
						MessageBox.Show("无效列名：" + text, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						IL_5E8:
						goto IL_7D2;
					}
					IL_148:
					num2 = 26;
				}
				IL_159:
				num2 = 27;
				this.OO_0._0_oO..PathSeparator = "\\";
				IL_16C:
				num2 = 28;
				int num3 = array.Length - 1;
				int j = 0;
				while (j <= num3)
				{
					IL_17F:
					num2 = 29;
					DataRow value = array[j];
					IL_189:
					num2 = 30;
					if (j <= 0)
					{
						goto IL_1BE;
					}
					IL_191:
					num2 = 31;
					if (Operators.CompareString(array[j][Column].ToString(), array[j - 1][Column].ToString(), true) != 0)
					{
						goto IL_1BE;
					}
					IL_21C:
					num2 = 39;
					j++;
					continue;
					IL_1BE:
					num2 = 33;
					string text2;
					if (Operators.CompareString(Separator, "\\", true) == 0)
					{
						IL_1CF:
						num2 = 34;
						text2 = array[j][Column].ToString();
					}
					else
					{
						IL_1E5:
						num2 = 36;
						text2 = array[j][Column].ToString().Replace(Separator, "\\");
					}
					IL_204:
					num2 = 37;
					list.Add(text2);
					IL_20F:
					num2 = 38;
					dictionary.Add(text2, value);
					goto IL_21C;
				}
				IL_22E:
				num2 = 40;
				if (Operators.CompareString(Separator, "\\", true) == 0 || Operators.CompareString(Sort, Column, true) != 0)
				{
					goto IL_254;
				}
				IL_24A:
				num2 = 41;
				list.Sort();
				IL_254:
				num2 = 42;
				List<string>.Enumerator enumerator = list.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text3 = enumerator.Current;
					IL_26E:
					num2 = 43;
					string[] array4 = text3.Split(new char[]
					{
						'\\'
					});
					IL_285:
					num2 = 44;
					DataRow tag = dictionary[text3];
					IL_293:
					num2 = 45;
					int num4;
					if (treeNode != null)
					{
						for (;;)
						{
							IL_29D:
							num2 = 47;
							if (text3.StartsWith(treeNode.FullPath + "\\"))
							{
								break;
							}
							IL_362:
							num2 = 61;
							treeNode = treeNode.ParentNode;
							IL_36E:
							num2 = 62;
							if (treeNode == null)
							{
								goto IL_378;
							}
						}
						IL_2BD:
						num2 = 48;
						num4 = treeNode.Level + 1;
						IL_2CB:
						num2 = 49;
						if (flag)
						{
							IL_2D2:
							num2 = 50;
							if (treeNode.Nodes.Contains(array4[num4]))
							{
								IL_2E8:
								num2 = 51;
								treeNode = treeNode.Nodes[array4[num4]];
							}
							else
							{
								IL_300:
								num2 = 53;
								treeNode = treeNode.Nodes.Add(array4[num4], array4[num4]);
							}
						}
						else
						{
							IL_31D:
							num2 = 55;
							treeNode = treeNode.Nodes.Add(array4[num4], array4[num4]);
						}
						IL_338:
						num2 = 56;
						if (array2.Length == 0)
						{
							IL_341:
							num2 = 57;
							treeNode.BaseNode.Tag = tag;
						}
						IL_352:
						num2 = 58;
						num4 = treeNode.Level + 1;
					}
					IL_378:
					num2 = 65;
					if (treeNode == null)
					{
						IL_37F:
						num2 = 66;
						treeNode = this.Nodes[array4[0]];
						IL_393:
						num2 = 67;
						if (treeNode == null)
						{
							IL_39A:
							num2 = 68;
							treeNode = this.Nodes.Add(array4[0], array4[0]);
						}
						IL_3B2:
						num2 = 69;
						if (array2.Length == 0)
						{
							IL_3BB:
							num2 = 70;
							treeNode.BaseNode.Tag = tag;
						}
						IL_3CC:
						num2 = 71;
						num4 = 1;
					}
					IL_3D2:
					num2 = 72;
					int num5 = num4;
					int num6 = array4.Length - 1;
					for (int k = num5; k <= num6; k++)
					{
						IL_3E6:
						num2 = 73;
						if (flag)
						{
							IL_3ED:
							num2 = 74;
							if (treeNode.Nodes.Contains(array4[k]))
							{
								IL_403:
								num2 = 75;
								treeNode = treeNode.Nodes[array4[k]];
							}
							else
							{
								IL_41B:
								num2 = 77;
								treeNode = treeNode.Nodes.Add(array4[k], array4[k]);
							}
						}
						else
						{
							IL_438:
							num2 = 79;
							treeNode = treeNode.Nodes.Add(array4[k], array4[k]);
						}
						IL_453:
						num2 = 80;
						if (array2.Length == 0)
						{
							IL_45C:
							num2 = 81;
							treeNode.BaseNode.Tag = tag;
						}
						IL_46D:
						num2 = 82;
					}
					IL_47F:
					num2 = 83;
				}
				IL_48E:
				num2 = 84;
				((IDisposable)enumerator).Dispose();
				IL_49E:
				num2 = 85;
				if (Operators.CompareString(CaptionColumn, "", true) <= 0 && array2.Length <= 0)
				{
					goto IL_5CA;
				}
				IL_4BB:
				num2 = 86;
				if (dictionary.Count <= 0)
				{
					goto IL_5CA;
				}
				IL_4CB:
				num2 = 87;
				for (int l = this.AllNodes.Count - 1; l >= 0; l += -1)
				{
					IL_4E2:
					num2 = 88;
					TreeNode treeNode2 = this.AllNodes[l];
					IL_4F4:
					num2 = 89;
					string text2 = treeNode2.FullPath;
					IL_4FF:
					num2 = 90;
					if (dictionary.ContainsKey(text2))
					{
						IL_50F:
						num2 = 91;
						if (Operators.CompareString(CaptionColumn, "", true) > 0)
						{
							IL_522:
							num2 = 92;
							treeNode2.Text = dictionary[text2][CaptionColumn].ToString();
						}
						IL_540:
						num2 = 93;
						if (array2.Length > 0)
						{
							IL_54A:
							num2 = 94;
							string text4 = "";
							IL_554:
							num2 = 95;
							foreach (string columnName in array2)
							{
								IL_567:
								num2 = 96;
								text4 = text4 + "\t" + dictionary[text2][columnName].ToString();
								IL_58C:
								num2 = 97;
							}
							IL_59D:
							num2 = 98;
							treeNode2.Tag = text4.Trim(new char[]
							{
								'\t'
							});
						}
					}
					IL_5B9:
					num2 = 99;
				}
				IL_5CA:
				num2 = 100;
				this.OO_0._0_oO..PathSeparator = pathSeparator;
				IL_5DA:
				num2 = 101;
				this.OO_0._0_oO..EndUpdate();
				goto IL_5E8;
				IL_5ED:
				int num7 = num8 + 1;
				num8 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num7);
				IL_793:
				goto IL_7C7;
				IL_795:
				num8 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7A5:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num8 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_795;
			}
			IL_7C7:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7D2:
			if (num8 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06005734 RID: 22324 RVA: 0x00225448 File Offset: 0x00223648
		[o_00__("1974")]
		public void Save(string FileName, bool All = false)
		{
			OO_00oOO.FileSys.WriteAllText(FileName, this.SaveToString(All), false, Encoding.Unicode);
		}

		// Token: 0x06005735 RID: 22325 RVA: 0x00225464 File Offset: 0x00223664
		[o_00__("1975")]
		public void Load(string FileName)
		{
			if (OO_00oOO.FileSys.FileExists(FileName))
			{
				string str = OO_00oOO.FileSys.ReadAllText(FileName, Encoding.Unicode);
				this.LoadFromString(str);
				return;
			}
			MessageBox.Show("没有找到文件：" + FileName, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06005736 RID: 22326 RVA: 0x002254B0 File Offset: 0x002236B0
		[o_00__("2015")]
		public void LoadFromString(string Str1)
		{
			this.NodesSettingString = Str1;
		}

		// Token: 0x06005737 RID: 22327 RVA: 0x002254BC File Offset: 0x002236BC
		[o_00__("2014")]
		public string SaveToString(bool All = false)
		{
			string result = null;
			if (All)
			{
				O_0_OoOoO.oo_._0o.(this.OO_0._0_oO..Nodes, ref result);
			}
			else
			{
				O_0_OoOoO.O__o0O__oO._.(this.OO_0._0_oO..Nodes, ref result);
			}
			return result;
		}

		// Token: 0x06005738 RID: 22328 RVA: 0x002254F5 File Offset: 0x002236F5
		public void BeginEdit()
		{
			if (this.OO_0._0_oO..SelectedNode != null)
			{
				this.OO_0._0_oO..LabelEdit = true;
				this.OO_0._0_oO..SelectedNode.BeginEdit();
			}
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x06005739 RID: 22329 RVA: 0x00225520 File Offset: 0x00223720
		[o_00__("2302")]
		public List<TreeNode> AllNodes
		{
			get
			{
				List<TreeNode> list = new List<TreeNode>();
				oooO0.o_0o_.oOOoo0o.(this.OO_0._0_oO..Nodes, list);
				return list;
			}
		}

		// Token: 0x0600573A RID: 22330 RVA: 0x00225545 File Offset: 0x00223745
		[o_00__("2439")]
		public void StopRedraw()
		{
			this.OO_0._0_oO..BeginUpdate();
		}

		// Token: 0x0600573B RID: 22331 RVA: 0x00225552 File Offset: 0x00223752
		[o_00__("2440")]
		public void ResumeRedraw()
		{
			this.OO_0._0_oO..EndUpdate();
		}

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x0600573C RID: 22332 RVA: 0x00225560 File Offset: 0x00223760
		// (set) Token: 0x0600573D RID: 22333 RVA: 0x00225590 File Offset: 0x00223790
		public bool RaiseCheckedEventAnyWay
		{
			get
			{
				return !(this.OO_0._0_oO. is Oo_ooO0O) || ((Oo_ooO0O)this.OO_0._0_oO.).oO0_.oo_o.();
			}
			set
			{
				if (this.OO_0._0_oO. is Oo_ooO0O)
				{
					((Oo_ooO0O)this.OO_0._0_oO.).oO0_.oo_o.(value);
				}
			}
		}

		// Token: 0x04002247 RID: 8775
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04002248 RID: 8776
		private string <<EMPTY_NAME>>;

		// Token: 0x04002249 RID: 8777
		private string <<EMPTY_NAME>>;

		// Token: 0x0400224A RID: 8778
		private TreeNodes a;

		// Token: 0x0400224B RID: 8779
		private StaticLocalInitFlag a;
	}
}
