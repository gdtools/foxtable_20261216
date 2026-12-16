using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022C RID: 556
	[o_00__("A0146")]
	public class wui
	{
		// Token: 0x060019CB RID: 6603 RVA: 0x000A6D10 File Offset: 0x000A4F10
		public wui()
		{
			this.OO.OO_oO0oO0_O. = "utf-8";
			this.OoOOO_.o. = new Dictionary<string, wElement>();
			this.OO.OO_oO0oO0_O. = new Dictionary<string, wElement>();
			this.oooo.0o_oooOo0. = "/weui";
			this.OoOOO_.o. = new List<string>();
			this.OO.OO_oO0oO0_O. = new List<string>();
			this.oooo.0o_oooOo0. = new List<string>();
			this.oO_00OOO_O.o_. = new List<string>();
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x060019CC RID: 6604 RVA: 0x000A6D7B File Offset: 0x000A4F7B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> Scripts
		{
			get
			{
				return this.oooo.0o_oooOo0.;
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x000A6D83 File Offset: 0x000A4F83
		// (set) Token: 0x060019CE RID: 6606 RVA: 0x000A6D8B File Offset: 0x000A4F8B
		public string Title
		{
			get
			{
				return this.OoOOO_.o.;
			}
			set
			{
				this.OoOOO_.o. = value;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x000A6D94 File Offset: 0x000A4F94
		// (set) Token: 0x060019D0 RID: 6608 RVA: 0x000A6D9C File Offset: 0x000A4F9C
		public string WeUIPath
		{
			get
			{
				return this.oooo.0o_oooOo0.;
			}
			set
			{
				this.oooo.0o_oooOo0. = value;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x000A6DA5 File Offset: 0x000A4FA5
		// (set) Token: 0x060019D2 RID: 6610 RVA: 0x000A6DAD File Offset: 0x000A4FAD
		public string Charset
		{
			get
			{
				return this.OO.OO_oO0oO0_O.;
			}
			set
			{
				this.OO.OO_oO0oO0_O. = value;
			}
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x000A6DB8 File Offset: 0x000A4FB8
		[o_00__("A007")]
		public wForm AddForm(string pid, string id, string Action)
		{
			if (Operators.CompareString(pid, "", true) > 0)
			{
				pid = pid.ToLower().Trim();
			}
			id = id.ToLower().Trim();
			wForm wForm = new wForm(pid, id, Action);
			this.OoOOO_.o..Add(id, wForm);
			return wForm;
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x000A6E08 File Offset: 0x000A5008
		[o_00__("A007")]
		public wForm AddForm(string ParentID, string id, string Action, string Method)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			id = id.ToLower().Trim();
			wForm wForm = new wForm(ParentID, id, Action, Method);
			this.OoOOO_.o..Add(id, wForm);
			return wForm;
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x000A6E58 File Offset: 0x000A5058
		[EditorBrowsable(EditorBrowsableState.Never)]
		public wGroupTitle AddSubTitle(string pid, string ID, string Text)
		{
			if (Operators.CompareString(pid, "", true) > 0)
			{
				pid = pid.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wGroupTitle wGroupTitle = new wGroupTitle(pid, ID, Text);
			this.OoOOO_.o..Add(ID, wGroupTitle);
			return wGroupTitle;
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x000A6EA8 File Offset: 0x000A50A8
		[o_00__("A0052")]
		public wRadioGroup AddRadioGroup(string ParentID, string ID, string Text = "")
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wRadioGroup wRadioGroup = new wRadioGroup(ParentID, ID, Text);
			this.OoOOO_.o..Add(ID, wRadioGroup);
			return wRadioGroup;
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000A6EF8 File Offset: 0x000A50F8
		[o_00__("A0053")]
		public wCheckGroup AddCheckGroup(string ParentID, string ID, string Text = "")
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wCheckGroup wCheckGroup = new wCheckGroup(ParentID, ID, Text);
			this.OoOOO_.o..Add(ID, wCheckGroup);
			return wCheckGroup;
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x000A6F48 File Offset: 0x000A5148
		[o_00__("A0045")]
		public wInputGroup AddInputGroup(string ParentID, string ID, string Text = "")
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wInputGroup wInputGroup = new wInputGroup(ParentID, ID, Text);
			this.OoOOO_.o..Add(ID, wInputGroup);
			return wInputGroup;
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x000A6F98 File Offset: 0x000A5198
		[o_00__("A0008")]
		public wButtonGroup AddButtonGroup(string ParentID, string ID, bool Vertical = false)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wButtonGroup wButtonGroup = new wButtonGroup(ParentID, ID, Vertical);
			this.OoOOO_.o..Add(ID, wButtonGroup);
			return wButtonGroup;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x000A6FE8 File Offset: 0x000A51E8
		[o_00__("A0077")]
		public wGrid AddGrid(string ParentID, string ID)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wGrid wGrid = new wGrid(ParentID, ID);
			this.OoOOO_.o..Add(ID, wGrid);
			return wGrid;
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x000A7034 File Offset: 0x000A5234
		[o_00__("A0075")]
		public wPageTitle AddPageTitle(string ParentID, string ID, string Title, string SubTitle = "")
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wPageTitle wPageTitle = new wPageTitle(ParentID, ID, Title, SubTitle);
			this.OoOOO_.o..Add(ID, wPageTitle);
			return wPageTitle;
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000A7084 File Offset: 0x000A5284
		[o_00__("A0086")]
		public wPageFooter AddPageFooter(string ParentID, string ID, string FootText, int Position = 1)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wPageFooter wPageFooter = new wPageFooter(ParentID, ID, FootText, Position);
			this.OoOOO_.o..Add(ID, wPageFooter);
			return wPageFooter;
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x000A70D4 File Offset: 0x000A52D4
		[o_00__("A0076")]
		public wListGroup AddListGroup(string ParentID, string ID, string Text)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wListGroup wListGroup = new wListGroup(ParentID, ID, Text);
			this.OoOOO_.o..Add(ID, wListGroup);
			return wListGroup;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000A7124 File Offset: 0x000A5324
		[o_00__("A0078")]
		public wPanelGroup AddPanelGroup(string ParentID, string ID, string Text)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wPanelGroup wPanelGroup = new wPanelGroup(ParentID, ID, Text);
			this.OoOOO_.o..Add(ID, wPanelGroup);
			return wPanelGroup;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x000A7174 File Offset: 0x000A5374
		[o_00__("A0079")]
		public wArticle AddArticle(string ParentID, string ID)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wArticle wArticle = new wArticle(ParentID, ID, this.OoOOO_.o.);
			this.OoOOO_.o..Add(ID, wArticle);
			return wArticle;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x000A71C8 File Offset: 0x000A53C8
		[o_00__("A0058")]
		public wMsgPage AddMsgPage(string ParentID, string ID, string Title, string Description)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wMsgPage wMsgPage = new wMsgPage(ParentID, ID, Title, Description);
			this.OoOOO_.o..Add(ID, wMsgPage);
			return wMsgPage;
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000A7218 File Offset: 0x000A5418
		[o_00__("A0082")]
		public wToast AddToast(string ParentID, string ID, string Text, int Type)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wToast wToast = new wToast(ParentID, ID, Text, Type);
			this.OoOOO_.o..Add(ID, wToast);
			return wToast;
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000A7268 File Offset: 0x000A5468
		[o_00__("A0080")]
		public wDialog AddDialog(string ParentID, string ID, string title, string content)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wDialog wDialog = new wDialog(ParentID, ID, title, content);
			this.OoOOO_.o..Add(ID, wDialog);
			return wDialog;
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x000A72B8 File Offset: 0x000A54B8
		[o_00__("A0084")]
		public wActionSheet AddActionSheet(string ParentID, string ID)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wActionSheet wActionSheet = new wActionSheet(ParentID, ID);
			this.OoOOO_.o..Add(ID, wActionSheet);
			return wActionSheet;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000A7304 File Offset: 0x000A5504
		[o_00__("A0109")]
		public wPage AddPage(string ParentID, string ID, bool Visible = true)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wPage wPage = new wPage(ParentID, ID, Visible);
			this.OoOOO_.o..Add(ID, wPage);
			return wPage;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x000A7354 File Offset: 0x000A5554
		[o_00__("A0081")]
		public wTabbar AddTabBar(string ParentID, string ID, int Position)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wTabbar wTabbar = new wTabbar(ParentID, ID, Position);
			this.OoOOO_.o..Add(ID, wTabbar);
			return wTabbar;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000A73A4 File Offset: 0x000A55A4
		[o_00__("A0083")]
		public wToptips AddToptips(string ParentID, string ID, string Text)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wToptips wToptips = new wToptips(ParentID, ID, Text);
			this.OoOOO_.o..Add(ID, wToptips);
			return wToptips;
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000A73F4 File Offset: 0x000A55F4
		[o_00__("A0063")]
		public wTable AddTable(string ParentID, string ID)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wTable wTable = new wTable(ParentID, ID);
			this.OoOOO_.o..Add(ID, wTable);
			return wTable;
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x000A7440 File Offset: 0x000A5640
		[o_00__("A0085")]
		public wPreview AddPreview(string ParentID, string ID, string HeadText, string HeadValue)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wPreview wPreview = new wPreview(ParentID, ID, HeadText, HeadValue);
			this.OoOOO_.o..Add(ID, wPreview);
			return wPreview;
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x000A7490 File Offset: 0x000A5690
		[o_00__("A0087")]
		public wGallery AddGallery(string ParentID, string ID, bool Visible = true, bool AutoHide = false)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wGallery wGallery = new wGallery(ParentID, ID, Visible, AutoHide);
			this.OoOOO_.o..Add(ID, wGallery);
			return wGallery;
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x000A74E0 File Offset: 0x000A56E0
		[o_00__("A0098")]
		public wProgress AddProgress(string ParentID, string ID, bool Visible = true, int Value = 0)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			ID = ID.ToLower().Trim();
			wProgress wProgress = new wProgress(ParentID, ID, Visible, Value);
			this.OoOOO_.o..Add(ID, wProgress);
			return wProgress;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000A7530 File Offset: 0x000A5730
		[o_00__("A0042")]
		public void AppendCookie(string name, string value, int expires = -1)
		{
			if (Operators.CompareString(value, "", true) == 0)
			{
				this.DeleteCookie(name);
				return;
			}
			value = OO_00oOO.Oo.__O_o_0.(value);
			if (value.IndexOf("'") >= 0)
			{
				value = value.Replace("'", "%27");
			}
			name = OO_00oOO.Oo.__O_o_0.(name);
			string item;
			if (expires == -1)
			{
				item = string.Concat(new string[]
				{
					"document.cookie='",
					name,
					"=",
					value,
					";path =/';"
				});
			}
			else
			{
				long value2 = (long)expires * 60L * 1000L;
				item = string.Concat(new string[]
				{
					"document.cookie='",
					name,
					"=",
					value,
					";path=/;expires=' + new Date(Date.now() + ",
					Conversions.ToString(value2),
					").toGMTString();"
				});
			}
			this.oO_00OOO_O.o_..Add(item);
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000A7612 File Offset: 0x000A5812
		[o_00__("A0042")]
		public void DeleteCookie(string Name)
		{
			Name = OO_00oOO.Oo.__O_o_0.(Name);
			this.oO_00OOO_O.o_..Add("document.cookie='" + Name + "= ;path=/;expires=' + new Date().toGMTString();");
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000A7637 File Offset: 0x000A5837
		[o_00__("A0042")]
		public void ClearCookie()
		{
			this.oO_00OOO_O.o_..Add("clearCookie()");
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000A7649 File Offset: 0x000A5849
		[o_00__("A0061")]
		public void AppendHTML(string HTML, bool Head = false)
		{
			if (Head)
			{
				this.OoOOO_.o..Add(HTML);
				return;
			}
			this.OO.OO_oO0oO0_O..Add(HTML);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x000A7668 File Offset: 0x000A5868
		[o_00__("A0097")]
		public void InsertHTML(string HTML)
		{
			string text = o00O_O.oo0.0o0_0.(6);
			while (this.OoOOO_.o..ContainsKey(text))
			{
				text = o00O_O.oo0.0o0_0.(6);
			}
			wRawHtml value = new wRawHtml("", text, HTML);
			this.OoOOO_.o..Add(text, value);
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x000A76B0 File Offset: 0x000A58B0
		[o_00__("A0097")]
		public void InsertHTML(string ParentID, string HTML)
		{
			if (Operators.CompareString(ParentID, "", true) > 0)
			{
				ParentID = ParentID.ToLower().Trim();
			}
			string text = o00O_O.oo0.0o0_0.(6);
			while (this.OoOOO_.o..ContainsKey(text))
			{
				text = o00O_O.oo0.0o0_0.(6);
			}
			wRawHtml value = new wRawHtml(ParentID, text, HTML);
			this.OoOOO_.o..Add(text, value);
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x000A7710 File Offset: 0x000A5910
		public string Build()
		{
			this.OO.OO_oO0oO0_O..Clear();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<!DOCTYPE html>");
			stringBuilder.AppendLine("<html lang='zh-cmn-Hans'>");
			stringBuilder.AppendLine("<head>");
			stringBuilder.AppendLine("<meta charset='" + this.Charset + "'>");
			stringBuilder.AppendLine("<meta name='viewport' content='width=device-width,initial-scale=1,user-scalable=0'>");
			stringBuilder.AppendLine("<link rel='stylesheet' href='" + this.WeUIPath + "/weui.min.css'/>");
			stringBuilder.AppendLine("<link rel='stylesheet' href='" + this.WeUIPath + "/weui.me.css'/>");
			stringBuilder.AppendLine("<link rel='icon' href='data: ;base64,='>");
			stringBuilder.AppendLine("<title>" + this.OoOOO_.o. + "</title>");
			stringBuilder.AppendLine("<script src='" + this.WeUIPath + "/weui.me.js'></script>");
			if (this.oO_00OOO_O.o_..Count > 0)
			{
				stringBuilder.AppendLine("<script>");
				try
				{
					foreach (string value in this.oO_00OOO_O.o_.)
					{
						stringBuilder.AppendLine(value);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				stringBuilder.AppendLine("</script>");
			}
			try
			{
				foreach (string value2 in this.OoOOO_.o.)
				{
					stringBuilder.AppendLine(value2);
				}
			}
			finally
			{
				List<string>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			stringBuilder.AppendLine("</head>");
			stringBuilder.AppendLine("<body ontouchstart='' onload='onload()'>");
			try
			{
				foreach (string key in this.OoOOO_.o..Keys)
				{
					if (Operators.CompareString(this.OoOOO_.o.[key].PID, "", true) == 0)
					{
						((O__O__OoO_)this.OoOOO_.o.[key]).O.O_oO__00_OO.(stringBuilder, this);
					}
				}
			}
			finally
			{
				Dictionary<string, wElement>.KeyCollection.Enumerator enumerator3;
				((IDisposable)enumerator3).Dispose();
			}
			try
			{
				foreach (string key2 in this.OO.OO_oO0oO0_O..Keys)
				{
					if (Operators.CompareString(this.OO.OO_oO0oO0_O.[key2].PID, "", true) == 0)
					{
						((O__O__OoO_)this.OO.OO_oO0oO0_O.[key2]).O.O_oO__00_OO.(stringBuilder, this);
					}
				}
			}
			finally
			{
				Dictionary<string, wElement>.KeyCollection.Enumerator enumerator4;
				((IDisposable)enumerator4).Dispose();
			}
			try
			{
				foreach (string value3 in this.OO.OO_oO0oO0_O.)
				{
					stringBuilder.AppendLine(value3);
				}
			}
			finally
			{
				List<string>.Enumerator enumerator5;
				((IDisposable)enumerator5).Dispose();
			}
			if (this.oooo.0o_oooOo0..Count > 0)
			{
				stringBuilder.AppendLine("<script>");
				try
				{
					foreach (string value4 in this.Scripts)
					{
						stringBuilder.AppendLine(value4);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator6;
					((IDisposable)enumerator6).Dispose();
				}
				stringBuilder.AppendLine("</script>");
			}
			stringBuilder.AppendLine("</body>");
			stringBuilder.AppendLine("</html>");
			return stringBuilder.ToString();
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x000A7A88 File Offset: 0x000A5C88
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string BuildHtml(O__O__OoO_ ele)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ele.O.O_oO__00_OO.(stringBuilder, this);
			return stringBuilder.ToString();
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x000A7AAC File Offset: 0x000A5CAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string BuildHtml(string ID)
		{
			try
			{
				foreach (string text in this.OoOOO_.o..Keys)
				{
					if (Operators.CompareString(text, ID, true) == 0 && this.OoOOO_.o.[text] is O__O__OoO_)
					{
						return this.BuildHtml((O__O__OoO_)this.OoOOO_.o.[text]);
					}
				}
			}
			finally
			{
				Dictionary<string, wElement>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return "";
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x000A7B3C File Offset: 0x000A5D3C
		public void Save(string FileName)
		{
			string text = this.Build();
			OO_00oOO.FileSys.WriteAllText(FileName, text, false, Encoding.GetEncoding(this.Charset));
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x000A7B68 File Offset: 0x000A5D68
		[o_00__("A0137")]
		public static string ImageToBase64(Image img)
		{
			MemoryStream memoryStream = new MemoryStream();
			img.Save(memoryStream, ImageFormat.Png);
			return "data:image/png;base64," + Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x04000AE3 RID: 2787
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE4 RID: 2788
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE5 RID: 2789
		internal Dictionary<string, wElement> <<EMPTY_NAME>>;

		// Token: 0x04000AE6 RID: 2790
		internal Dictionary<string, wElement> <<EMPTY_NAME>>;

		// Token: 0x04000AE7 RID: 2791
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE8 RID: 2792
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000AE9 RID: 2793
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000AEA RID: 2794
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000AEB RID: 2795
		private List<string> <<EMPTY_NAME>>;
	}
}
