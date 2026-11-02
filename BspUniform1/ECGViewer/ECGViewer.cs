/***************************************************************************
Copyright 2012-2014,2021, van Ettinger Information Technology, Lopik, The Netherlands
Copyright 2008-2010, Thoraxcentrum, Erasmus MC, Rotterdam, The Netherlands

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

	http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.

Written by Maarten JB van Ettinger.

Modified by B.S.P. (2026-10-31): standard Windows UI (MenuStrip, toolbar, status
strip, docked resizable waveform area), Simplified Chinese captions, drag and drop.
This file must stay UTF-8 with BOM: saved as GBK without a BOM, the compiler on a
non-Chinese Windows read it with the ANSI code page and every caption became mojibake.

****************************************************************************/
using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

using ECGConversion;
using ECGConversion.ECGDiagnostic;
using ECGConversion.ECGGlobalMeasurements;
using ECGConversion.ECGSignals;

namespace ECGViewer
{
	/// <summary>
	/// The ECG viewer window: shows one ECG file in any format the toolkit (and its plugins) can read.
	/// Used as its own program (ECGViewer.exe) and in-process by the launcher.
	/// </summary>
	public partial class ECGViewer : System.Windows.Forms.Form
	{
		private const string AppTitle = "心电图查看器";

		private UnknownECGReader _ECGReader = null;
		private IECGFormat _CurrentECG = null;
		private IECGFormat CurrentECG
		{
			get
			{
				lock (this)
				{
					return _CurrentECG;
				}
			}
			set
			{
				lock (this)
				{
					_Zoom = 1;
					menuZoomIn.Enabled = true;
					menuZoomOut.Enabled = false;

					_OffsetX = 0;
					_OffsetY = 0;

					if ((_CurrentECG != null)
					&&	(_CurrentECG != value))
						_CurrentECG.Dispose();

					if (value == null)
					{
						if (_CurrentECG != null)
							_CurrentECG.Dispose();

						_CurrentECG = null;
						_CurrentSignal = null;
						ECGTimeScrollbar.Visible = false;
						ECGTimeScrollbar.Enabled = false;
					}
					else
					{
						ECGTimeScrollbar.Visible = true;
						ECGTimeScrollbar.Enabled = false;

						Gain = 10f;
						_CurrentECG = value;

						if (_CurrentECG.Signals.getSignals(out _CurrentSignal) != 0)
						{
							this.statusBar.Text = "读取波形数据失败！";

							_CurrentECG.Dispose();
							_CurrentECG = null;
						}
						else
						{
							if (_CurrentSignal != null)
							{
								for (int i=0,e=_CurrentSignal.NrLeads;i < e;i++)
								{
									ECGTool.NormalizeSignal(_CurrentSignal[i].Rhythm, _CurrentSignal.RhythmSamplesPerSecond);
								}
							}

							Signals sig = _CurrentSignal.CalculateTwelveLeads();
							if (sig == null)
								sig = _CurrentSignal.CalculateFifteenLeads();

							if (sig != null)
								_CurrentSignal = sig;

							if (_CurrentSignal.IsBuffered)
							{
								BufferedSignals bs = _CurrentSignal.AsBufferedSignals;

								bs.LoadSignal(bs.RealRhythmStart, bs.RealRhythmStart + 60 * bs.RhythmSamplesPerSecond);

								ECGTimeScrollbar.Minimum = 0;
								ECGTimeScrollbar.Maximum = bs.RealRhythmEnd - bs.RealRhythmStart;
								ECGTimeScrollbar.Value = 0;
								ECGTimeScrollbar.SmallChange = _CurrentSignal.RhythmSamplesPerSecond;
								ECGTimeScrollbar.LargeChange = _CurrentSignal.RhythmSamplesPerSecond;
							}
							else
							{
								int start, end;

								_CurrentSignal.CalculateStartAndEnd(out start, out end);

								ECGTimeScrollbar.Minimum = 0;
								ECGTimeScrollbar.Maximum = end - start;
								ECGTimeScrollbar.Value = 0;
								ECGTimeScrollbar.SmallChange = _CurrentSignal.RhythmSamplesPerSecond;
								ECGTimeScrollbar.LargeChange = _CurrentSignal.RhythmSamplesPerSecond;
							}
						}

						if (_CurrentECG != null)
						{
							ECGDraw.ECGDrawType dt = ECGDraw.PossibleDrawTypes(_CurrentSignal);

							menuLeadFormatRegular.Enabled = (dt & ECGDraw.ECGDrawType.Regular) != 0;
							menuLeadFormatThreeXFour.Enabled = (dt & ECGDraw.ECGDrawType.ThreeXFour) != 0;
							menuLeadFormatThreeXFourPlusOne.Enabled = (dt & ECGDraw.ECGDrawType.ThreeXFourPlusOne) != 0;
							menuLeadFormatThreeXFourPlusThree.Enabled = (dt & ECGDraw.ECGDrawType.ThreeXFourPlusThree) != 0;
							menuLeadFormatSixXTwo.Enabled = (dt & ECGDraw.ECGDrawType.SixXTwo) != 0;
							menuLeadFormatMedian.Enabled = (dt & ECGDraw.ECGDrawType.Median) != 0;

							if ((menuLeadFormatThreeXFour.Checked && !menuLeadFormatThreeXFour.Enabled)
							||	(menuLeadFormatThreeXFourPlusOne.Checked && !menuLeadFormatThreeXFourPlusOne.Enabled)
							||	(menuLeadFormatThreeXFourPlusThree.Checked && !menuLeadFormatThreeXFourPlusThree.Enabled)
							||	(menuLeadFormatSixXTwo.Checked && !menuLeadFormatSixXTwo.Enabled)
							||	(menuLeadFormatMedian.Checked && !menuLeadFormatMedian.Enabled))
							{
								CheckLeadFormat(ECGDraw.ECGDrawType.Regular, false);
							}
						}
					}

					_DrawBuffer = null;
				}
			}
		}
		private Signals _CurrentSignal = null;
		private Bitmap DrawBuffer
		{
			get
			{
				lock (this)
				{
					return _DrawBuffer;
				}
			}
			set
			{
				lock (this)
				{
					if (_DrawBuffer != null)
						_DrawBuffer.Dispose();

					_DrawBuffer = value;
				}
			}
		}
		private Bitmap _DrawBuffer = null;
		private ECGDraw.ECGDrawType _DrawType = ECGDraw.ECGDrawType.Regular;
		private double _BottomCutoff = double.NaN;
		private double _TopCutoff = double.NaN;
		private bool _HasSaveSystems = false;

		// The menu items behind each toolbar drop-down, in the drop-down's order.
		private ToolStripMenuItem[] _LeadFormatItems;
		private ToolStripMenuItem[] _GainItems;
		private ToolStripMenuItem[] _PaperSpeedItems;
		private ToolStripMenuItem[] _FilterItems;
		private static readonly float[] GainValues = { 5f, 10f, 20f, 40f, 80f, 160f };
		private bool _SyncingToolbar = false;

		private float Gain
		{
			get
			{
				lock (this)
				{
					return _Gain;
				}
			}
			set
			{
				lock (this)
				{
					int index = Array.IndexOf(GainValues, value);

					if (index < 0)
						return;

					_Gain = value;

					for (int i = 0; i < _GainItems.Length; i++)
						_GainItems[i].Checked = i == index;
				}
			}
		}
		private float _Gain = 10f;

		public ECGViewer(string[] args)
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			_LeadFormatItems = new ToolStripMenuItem[] { menuLeadFormatRegular, menuLeadFormatThreeXFour, menuLeadFormatThreeXFourPlusOne, menuLeadFormatThreeXFourPlusThree, menuLeadFormatSixXTwo, menuLeadFormatMedian };
			_GainItems = new ToolStripMenuItem[] { menuGain1, menuGain2, menuGain3, menuGain4, menuGain8, menuGain16 };
			_PaperSpeedItems = new ToolStripMenuItem[] { menupaperSpeed25, menupaperSpeed50, menupaperSpeed100 };
			_FilterItems = new ToolStripMenuItem[] { menuFilterNone, menuFilter40Hz, menuFilterMuscle, menuItemHf };

			try
			{
				// The exe's own icon, also when the launcher shows this window in-process.
				this.Icon = Icon.ExtractAssociatedIcon(typeof(ECGViewer).Assembly.Location);
			}
			catch
			{
			}

			SetColors(-1);

			this.menuGridNone.Checked = ECGDraw.DisplayGrid == ECGDraw.GridType.None;
			this.menuGridOne.Checked = ECGDraw.DisplayGrid == ECGDraw.GridType.OneMillimeters;
			this.menuGridFive.Checked = ECGDraw.DisplayGrid == ECGDraw.GridType.FiveMillimeters;

			ECGConverter.Instance.OnNewPlugin += new ECGConverter.NewPluginDelegate(this.LoadECGMS);

			if (ECGConverter.Instance.allPluginsLoaded())
			{
				LoadECGMS(ECGConverter.Instance);
			}

			TopInfo(null);

			if (args.Length == 1)
			{
				OpenFile(args[0]);
			}
		}

		public string OpenECGFileFileName = "";

		private void ECGViewer_Load(object sender, System.EventArgs e)
		{
			Rectangle area = Screen.FromControl(this).WorkingArea;

			if ((this.Width > area.Width)
			||	(this.Height > area.Height))
				this.WindowState = FormWindowState.Maximized;
		}

		/// <summary>
		/// Reads a file with whichever reader recognises it and shows it.
		/// </summary>
		private bool OpenFile(string fileName)
		{
			Cursor oldCursor = this.Cursor;

			try
			{
				this.Cursor = Cursors.WaitCursor;
				this.statusBar.Text = "正在打开 " + Path.GetFileName(fileName) + " ...";
				this.statusStrip.Refresh();

				// The format readers are plugins, loaded in the background.
				ECGConverter.Instance.waitForLoadingAllPlugins();

				if (_ECGReader == null)
					_ECGReader = new UnknownECGReader();

				return ShowECG(_ECGReader.Read(fileName), fileName);
			}
			catch (Exception ex)
			{
				ShowECG(null, null);

				MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);

				return false;
			}
			finally
			{
				this.Cursor = oldCursor;
			}
		}

		/// <summary>
		/// Shows an ECG that has been read (null when reading failed).
		/// </summary>
		private bool ShowECG(IECGFormat format, string fileName)
		{
			OpenECGFileFileName = fileName ?? "";

			CurrentECG = format;

			bool ok = CurrentECG != null;

			if (ok)
			{
				this.statusBar.Text = "已打开文件";
				this.statusFile.Text = OpenECGFileFileName;
				this.Text = (OpenECGFileFileName.Length != 0) ? (Path.GetFileName(OpenECGFileFileName) + " - " + AppTitle) : AppTitle;
			}
			else
			{
				this.statusBar.Text = (fileName != null) ? "无法打开文件：格式不受支持或文件已损坏" : "";
				this.statusFile.Text = "";
				this.Text = AppTitle;
			}

			TopInfo(CurrentECG);

			DrawBuffer = null;
			this.InnerECGPanel.Refresh();

			return ok;
		}

		private void LoadECGMS(ECGConverter instance)
		{
			if (InvokeRequired)
			{
				Invoke(new ECGConverter.NewPluginDelegate(this.LoadECGMS), new object[] {instance});

				return;
			}

			menuOpenSystems.DropDownItems.Clear();
			menuSaveSystems.DropDownItems.Clear();

			string[] manSysList = instance.getSupportedManagementSystemsList();

			for (int i=0;i < manSysList.Length;i++)
			{
				ToolStripMenuItem item = new ToolStripMenuItem(manSysList[i], null, new EventHandler(menuECGMSOpen_Click));

				menuOpenSystems.DropDownItems.Add(item);

				if (instance.hasECGManagementSystemSaveSupport(i))
				{
					item = new ToolStripMenuItem(manSysList[i], null, new EventHandler(menuECGMSSave_Click));

					menuSaveSystems.DropDownItems.Add(item);
				}
			}

			if (menuOpenSystems.DropDownItems.Count > 0)
			{
				menuOpenSystems.Enabled = true;
			}
			else
			{
				menuOpenSystems.Enabled = false;
				menuOpenSystems.DropDownItems.Add(new ToolStripMenuItem("（无）"));
			}

			_HasSaveSystems = menuSaveSystems.DropDownItems.Count > 0;

			if (!_HasSaveSystems)
				menuSaveSystems.DropDownItems.Add(new ToolStripMenuItem("（无）"));

			menuSaveSystems.Enabled = _HasSaveSystems && (CurrentECG != null);
		}

		private void ECGViewer_Resize(object sender, EventArgs e)
		{
			if (this.WindowState == FormWindowState.Minimized)
				return;

			lock (this)
			{
				int oldSPS = 0,
					oldPos = ECGTimeScrollbar.Value;
				float oldGain = _Gain;

				if (_CurrentSignal != null)
					oldSPS = _CurrentSignal.RhythmSamplesPerSecond;

				_DrawBuffer = null;
				_CurrentSignal = null;

				CurrentECG = _CurrentECG;

				// Reloading the signal resets the gain; a resize must not.
				if (_CurrentECG != null)
					Gain = oldGain;

				if ((oldSPS != 0)
				&&	(_CurrentSignal != null)
				&&	(_DrawType != ECGDraw.ECGDrawType.Median))
				{
					ECGTimeScrollbar.Value = _CurrentSignal.IsBuffered ? oldPos : (oldPos * _CurrentSignal.RhythmSamplesPerSecond) / oldSPS;
				}

				if (ECGTimeScrollbar.Enabled && (_CurrentSignal != null))
				{
					ECGTimeScrollbar.LargeChange = _CurrentSignal.RhythmSamplesPerSecond;
				}
			}

			// The panels are docked; only the drawing has to be redone.
			this.ECGPanel.Refresh();
		}

		private void ECGViewer_DragEnter(object sender, DragEventArgs e)
		{
			e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
		}

		private void ECGViewer_DragDrop(object sender, DragEventArgs e)
		{
			string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];

			if ((files != null)
			&&	(files.Length > 0)
			&&	File.Exists(files[0]))
			{
				this.Activate();

				OpenFile(files[0]);
			}
		}

		private void menuOpenFile_Click(object sender, System.EventArgs e)
		{
			try
			{
				StringBuilder sb = new StringBuilder();

				sb.Append("所有心电文件 (*.*)|*.*");

				int i=0;

				System.Collections.ArrayList supportedList = new ArrayList();

				foreach (string format in ECGConverter.Instance.getSupportedFormatsList())
				{
					string extension = ECGConverter.Instance.getExtension(i);

					if (ECGConverter.Instance.hasUnknownReaderSupport(i++))
					{
						supportedList.Add(format);

						sb.Append('|');

						sb.Append(format);
						sb.Append(" 文件");

						if (extension == null)
							extension = "ecg";

						sb.Append(" (*.");
						sb.Append(extension);
						sb.Append(")|*.");
						sb.Append(extension);
					}
				}

				saveECGFileDialog.Filter = sb.ToString();

				openECGFileDialog.Title = "打开心电文件";
				openECGFileDialog.Filter = sb.ToString();
				DialogResult dr = this.openECGFileDialog.ShowDialog(this);

				if ((dr == DialogResult.OK)
				&&	File.Exists(this.openECGFileDialog.FileName))
				{
					if (openECGFileDialog.FilterIndex > 1)
					{
						string fmt = (string)supportedList[openECGFileDialog.FilterIndex - 2];
						IECGReader reader = ECGConverter.Instance.getReader(fmt);
						ECGConfig cfg = ECGConverter.Instance.getConfig(fmt);

						if (cfg != null)
						{
							Config cfgScreen = new Config(fmt, cfg);

							dr = cfgScreen.ShowDialog(this);

							if (dr != DialogResult.OK)
								return;
						}

						ShowECG(reader.Read(this.openECGFileDialog.FileName, 0, cfg), this.openECGFileDialog.FileName);
					}
					else
					{
						OpenFile(this.openECGFileDialog.FileName);
					}
				}
			}
			catch (Exception ex)
			{
				ShowECG(null, null);

				MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void menuSaveFile_Click(object sender, System.EventArgs e)
		{
			if (CurrentECG == null)
				return;

			try
			{
				StringBuilder sb = new StringBuilder();

				sb.Append("当前格式 (*.*)|*.*");

				int i=0;

				string[] supportedList = ECGConverter.Instance.getSupportedFormatsList();

				foreach (string format in supportedList)
				{
					string extension = ECGConverter.Instance.getExtension(i++);

					sb.Append('|');

					sb.Append(format);
					sb.Append(" 文件");

					if (extension == null)
						extension = "ecg";

					sb.Append(" (*.");
					sb.Append(extension);
					sb.Append(")|*.");
					sb.Append(extension);
				}

				saveECGFileDialog.Title = "另存为";
				saveECGFileDialog.Filter = sb.ToString();
				saveECGFileDialog.OverwritePrompt = true;
				DialogResult dr = saveECGFileDialog.ShowDialog(this);

				if (dr == DialogResult.OK)
				{
					int index = saveECGFileDialog.FilterIndex - 2;

					IECGFormat writeFile = CurrentECG;

					if (index >= 0)
					{
						ECGConfig cfg = ECGConverter.Instance.getConfig(index);

						if (cfg != null)
						{
							cfg["Lead Format"] = _DrawType.ToString();
							cfg["Gain"] = Gain.ToString();

							if (!double.IsNaN(_BottomCutoff))
								cfg["Filter Bottom Cutoff"] = _BottomCutoff.ToString();
							if (!double.IsNaN(_TopCutoff))
								cfg["Filter Top Cutoff"] = _TopCutoff.ToString();

							if (!double.IsNaN(_BottomCutoff)
							||  !double.IsNaN(_TopCutoff))
								cfg["Filter Number of Sections"] = "2";

							Config cfgScreen = new Config(supportedList[index], cfg);

							dr = cfgScreen.ShowDialog(this);
						}

						if (dr != DialogResult.OK)
							return;

						try
						{
							if (CurrentECG.GetType() != ECGConverter.Instance.getType(index))
							{
								if (((ECGConverter.Instance.Convert(CurrentECG, index, cfg, out writeFile) != 0)
								||	!writeFile.Works())
								&&	(writeFile != null))
								{
									writeFile.Dispose();
									writeFile = null;
								}
							}
						}
						catch
						{
							if (writeFile != null)
							{
								writeFile.Dispose();
								writeFile = null;
							}
						}

						if (writeFile == null)
						{
							MessageBox.Show(this, "文件格式转换失败！", "转换失败", MessageBoxButtons.OK, MessageBoxIcon.Error);

							return;
						}
					}

					ECGWriter.Write(writeFile, saveECGFileDialog.FileName, true);

					if (writeFile != CurrentECG)
						writeFile.Dispose();

					if (ECGWriter.getLastError() != 0)
					{
						MessageBox.Show(this, ECGWriter.getLastErrorMessage(), "保存文件失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
					else
					{
						this.statusBar.Text = "已保存到 " + saveECGFileDialog.FileName;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void menuECGMSOpen_Click(object sender, System.EventArgs e)
		{
			if (sender is ToolStripMenuItem temp)
			{
				if (!ECGConverter.Instance.hasECGManagementSystemSupport(temp.Text))
					return;

				try
				{
					OpenFromECGMS of = new OpenFromECGMS(ECGConverter.Instance.getECGManagementSystem(temp.Text));

					of.ShowDialog(this);

					IECGFormat ecg = of.SelectedECG;

					if (ecg != null)
					{
						ShowECG(ecg, "");
					}
				}
				catch (Exception ex)
				{
					ShowECG(null, null);

					MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void menuECGMSSave_Click(object sender, System.EventArgs e)
		{
			if (sender is ToolStripMenuItem temp)
			{
				if (!ECGConverter.Instance.hasECGManagementSystemSaveSupport(temp.Text))
					return;

				try
				{
					SaveToECGMS st = new SaveToECGMS(CurrentECG, ECGConverter.Instance.getECGManagementSystem(temp.Text));

					st.ShowDialog(this);
				}
				catch (Exception ex)
				{

					MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void menuClose_Click(object sender, System.EventArgs e)
		{
			try
			{
				if (CurrentECG != null)
				{
					ShowECG(null, null);

					this.statusBar.Text = "已关闭文件";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void menuExit_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void menuAbout_Click(object sender, EventArgs e)
		{
			Version version = typeof(ECGViewer).Assembly.GetName().Version;

			MessageBox.Show(this,
				AppTitle + "  版本 " + version.ToString(3) + "\n\n"
				+ "显示和转换 SCP-ECG、HL7 aECG 等格式的心电图文件。\n\n"
				+ "基于开源的 ECG Conversion Toolkit（Apache License 2.0），\n"
				+ "Copyright 2008-2010, 2019-2022 Thoraxcentrum, Erasmus MC, Rotterdam；\n"
				+ "Copyright 2012-2014 van Ettinger Information Technology, Lopik。",
				"关于" + AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void menuAddPluginFile_Click(object sender, System.EventArgs e)
		{
			try
			{
				openECGFileDialog.Title = "加载插件";
				openECGFileDialog.Filter = "程序集文件 (*.dll)|*.dll";
				DialogResult dr = openECGFileDialog.ShowDialog(this);

				if (dr == DialogResult.OK)
				{
					if (ECGConverter.AddPlugin(openECGFileDialog.FileName) != 0)
						MessageBox.Show(this, "所选文件不是受支持的插件！", "插件不受支持", MessageBoxButtons.OK, MessageBoxIcon.Warning);

				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void menuAddPluginDir_Click(object sender, System.EventArgs e)
		{
			try
			{
				DialogResult dr = folderBrowserDialog.ShowDialog(this);

				if (dr == DialogResult.OK)
				{
					if (ECGConverter.AddPlugins(folderBrowserDialog.SelectedPath) != 0)
						MessageBox.Show(this, "未能加载该目录中的全部插件！", "插件不受支持", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.ToString(), ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private float _PaperSpeed = 25.0f;
		private void InnerECGPanel_Paint(object sender, PaintEventArgs e)
		{
			SyncToolbar();

			lock (this)
			{
				if (_CurrentECG == null)
				{
					e.Graphics.Clear(this.ECGPanel.BackColor);

					TextRenderer.DrawText(
						e.Graphics,
						"选择“文件 → 打开”(Ctrl+O)，或把心电文件拖到这里",
						this.Font,
						this.InnerECGPanel.ClientRectangle,
						SystemColors.GrayText,
						TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);

					return;
				}

				if (_DrawBuffer == null)
				{
					// The whole panel, not the clip rectangle: a partial repaint must not size the buffer.
					int w = Math.Max(1, this.InnerECGPanel.ClientSize.Width),
						h = Math.Max(1, this.InnerECGPanel.ClientSize.Height);

					int n = 0;
					int[,] s = {{782, 492}, {1042, 657}, {1302, 822}};

					for (;n < s.GetLength(0);n++)
						if ((s[n, 0] > w)
						||	(s[n, 1] > h))
							break;

					n+=2;

					// zoom mode on
					if (_Zoom > 1)
					{
						n *= _Zoom;
						w *= _Zoom;
						h *= _Zoom;

						int start, end;

						if (_DrawType != ECGConversion.ECGDraw.ECGDrawType.Regular)
						{
							start = n * 5 * 33 + 1;
							end = n * 5 * 52 + 1;
						}
						else
						{
							_CurrentSignal.CalculateStartAndEnd(out start, out end);

							end = (int)(((end - start) * _PaperSpeed * n) / _CurrentSignal.RhythmSamplesPerSecond) + 1 + (n * 5);
							start = int.MaxValue;
						}

						if (w > end)
							w = end;

						if (w < InnerECGPanel.Width)
							w = InnerECGPanel.Width;

						if (h > start)
							h = start;

						if (h < InnerECGPanel.Height)
							h = InnerECGPanel.Height;
					}

					_DrawBuffer = new Bitmap(w, h);

					ECGConversion.ECGSignals.Signals drawSignal = _CurrentSignal;
					int nTime = ECGTimeScrollbar.Value;
					ECGDraw.DpiX = ECGDraw.DpiY = 25.4f * n;

					if (drawSignal.IsBuffered)
					{
						float fPixel_Per_s = (float)Math.Round(_PaperSpeed * ECGDraw.DpiX * ECGDraw.Inch_Per_mm);

						ECGConversion.ECGSignals.BufferedSignals bs = drawSignal.AsBufferedSignals;

						int nrSamplesToLoad = 10 * bs.RealRhythmSamplesPerSecond,
							value = bs.RealRhythmStart + ECGTimeScrollbar.Value;

						if (_DrawType == ECGConversion.ECGDraw.ECGDrawType.Regular)
						{
							nrSamplesToLoad = (int)((_DrawBuffer.Width * bs.RealRhythmSamplesPerSecond) / fPixel_Per_s);

							int multiple = (int)Math.Floor(_DrawBuffer.Height / (((5 * bs.NrLeads) + 3) * ECGDraw.DpiX * ECGDraw.Inch_Per_mm * 5));

							if (multiple > 1)
								nrSamplesToLoad *= multiple;
						}

						bs.LoadSignal(value, value + nrSamplesToLoad);

						nTime -= value;

						drawSignal = drawSignal.GetCopy();
					}

					if (drawSignal != null)
					{
						if (!double.IsNaN(_BottomCutoff))
						{
							if (!double.IsNaN(_TopCutoff))
							{
								drawSignal = drawSignal.ApplyBandpassFilter(_BottomCutoff, _TopCutoff);
							}
							else
							{
								drawSignal = drawSignal.ApplyHighpassFilter(_BottomCutoff);
							}
						}
						else if (!double.IsNaN(_TopCutoff))
						{
							drawSignal = drawSignal.ApplyLowpassFilter(_TopCutoff);
						}
					}

					int
						oldSPS = _CurrentSignal.RhythmSamplesPerSecond,
						ret = ECGDraw.DrawECG(Graphics.FromImage(_DrawBuffer), drawSignal, _DrawType, nTime, _PaperSpeed, _Gain);

					if (ret < 0)
					{
						Graphics g = Graphics.FromImage(_DrawBuffer);

						ret = ECGDraw.DrawECG(g, drawSignal, ECGDraw.ECGDrawType.Regular, nTime, _PaperSpeed, _Gain);
					}

					if (_DrawType != ECGDraw.ECGDrawType.Median)
					{
						if (!_CurrentSignal.IsBuffered)
						{
							ECGTimeScrollbar.Minimum = 0;
							ECGTimeScrollbar.SmallChange = _CurrentSignal.RhythmSamplesPerSecond;
							ECGTimeScrollbar.LargeChange = (ECGTimeScrollbar.LargeChange * _CurrentSignal.RhythmSamplesPerSecond) / oldSPS;
							ECGTimeScrollbar.Value = (ECGTimeScrollbar.Value * _CurrentSignal.RhythmSamplesPerSecond) / oldSPS;
							ECGTimeScrollbar.Maximum = (ECGTimeScrollbar.Maximum * _CurrentSignal.RhythmSamplesPerSecond) / oldSPS;
						}

						if ((ret >= 0)
						&&	((ret - ECGTimeScrollbar.Value) < ECGTimeScrollbar.Maximum))
						{
							ECGTimeScrollbar.Enabled = true;
							ECGTimeScrollbar.LargeChange =  Math.Max(ECGTimeScrollbar.LargeChange, ret - ECGTimeScrollbar.Value);
						}
						else
						{
							ECGTimeScrollbar.LargeChange = ECGTimeScrollbar.Maximum;
							ECGTimeScrollbar.Enabled = false;
						}
					}
					else
					{
						ECGTimeScrollbar.Enabled = false;
					}
				}

				if (_OffsetX < 0)
					_OffsetX = 0;
				else if (_OffsetX > (_DrawBuffer.Width - InnerECGPanel.Width))
					_OffsetX = _DrawBuffer.Width - InnerECGPanel.Width;

				if (_OffsetY < 0)
					_OffsetY = 0;
				else if (_OffsetY > (_DrawBuffer.Height - InnerECGPanel.Height))
					_OffsetY = _DrawBuffer.Height - InnerECGPanel.Height;

				e.Graphics.DrawImage(_DrawBuffer, this.InnerECGPanel.DisplayRectangle, _OffsetX, _OffsetY, this.InnerECGPanel.Size.Width, this.InnerECGPanel.Size.Height, GraphicsUnit.Pixel);
			}
		}

		/// <summary>
		/// Makes the toolbar's drop-downs show what the menus have checked.
		/// </summary>
		private void SyncToolbar()
		{
			if (_SyncingToolbar)
				return;

			_SyncingToolbar = true;

			try
			{
				bool open = _CurrentECG != null;

				SyncCombo(toolLeadFormat, _LeadFormatItems, open);
				SyncCombo(toolGain, _GainItems, open);
				SyncCombo(toolPaperSpeed, _PaperSpeedItems, open);
				SyncCombo(toolFilter, _FilterItems, open);

				toolZoomIn.Enabled = open && menuZoomIn.Enabled;
				toolZoomOut.Enabled = open && menuZoomOut.Enabled;
			}
			finally
			{
				_SyncingToolbar = false;
			}
		}

		private static void SyncCombo(ToolStripComboBox combo, ToolStripMenuItem[] items, bool enabled)
		{
			int index = Array.FindIndex(items, item => item.Checked);

			if (combo.Enabled != enabled)
				combo.Enabled = enabled;

			if (combo.SelectedIndex != index)
				combo.SelectedIndex = index;
		}

		private void ToolbarSelect(ToolStripComboBox combo, ToolStripMenuItem[] items)
		{
			if (_SyncingToolbar)
				return;

			int index = combo.SelectedIndex;

			if ((index >= 0)
			&&	(index < items.Length))
			{
				if (!items[index].Enabled)
					this.statusBar.Text = "当前记录不支持“" + combo.SelectedItem + "”";
				else if (!items[index].Checked)
					items[index].PerformClick();
			}

			SyncToolbar();

			this.InnerECGPanel.Focus();
		}

		private void toolLeadFormat_SelectedIndexChanged(object sender, EventArgs e)
		{
			ToolbarSelect(toolLeadFormat, _LeadFormatItems);
		}

		private void toolGain_SelectedIndexChanged(object sender, EventArgs e)
		{
			ToolbarSelect(toolGain, _GainItems);
		}

		private void toolPaperSpeed_SelectedIndexChanged(object sender, EventArgs e)
		{
			ToolbarSelect(toolPaperSpeed, _PaperSpeedItems);
		}

		private void toolFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
			ToolbarSelect(toolFilter, _FilterItems);
		}

		public void TopInfo(IECGFormat format)
		{
			bool open = format != null;

			menuClose.Enabled = open;
			menuSaveFile.Enabled = open;
			menuSaveSystems.Enabled = open && _HasSaveSystems;
			menuView.Enabled = open;
			menuPaperSpeed.Enabled = open;
			toolSave.Enabled = open;
			toolClose.Enabled = open;
			headerPanel.Visible = open;

			if ((format == null)
			||	(format.Demographics == null))
			{
				this.labelPatient.Text = "";
				this.labelPatientSecond.Text = "";
				this.labelTime.Text = "";
				this.labelDiagnostic.Text = "";
				this.labelDiagnostic.Visible = false;
			}
			else
			{
				try
				{
					StringBuilder sb = new StringBuilder();

					sb.Append("姓名：");

					if ((format.Demographics.FirstName != null)
					&&	(format.Demographics.FirstName.Length != 0))
					{
						sb.Append(format.Demographics.FirstName);
						sb.Append(" ");
					}

					sb.Append(format.Demographics.LastName);

					if ((format.Demographics.SecondLastName != null)
					&&	(format.Demographics.SecondLastName.Length != 0))
					{
						sb.Append('-');
						sb.Append(format.Demographics.SecondLastName);
					}

					sb.Append("\n患者 ID：");
					sb.Append(format.Demographics.PatientID);

					GlobalMeasurements gms;

					if ((format.GlobalMeasurements != null)
					&&	(format.GlobalMeasurements.getGlobalMeasurements(out gms) == 0)
					&&	(gms.measurment != null)
					&&	(gms.measurment.Length > 0)
					&&	(gms.measurment[0] != null))
					{
						int ventRate = (gms.VentRate == GlobalMeasurement.NoValue) ? 0 : (int) gms.VentRate,
							PRint = (gms.PRint == GlobalMeasurement.NoValue) ? 0 : (int) gms.measurment[0].PRint,
							QRSdur = (gms.QRSdur == GlobalMeasurement.NoValue) ? 0 : (int) gms.measurment[0].QRSdur,
							QT = (gms.QTdur == GlobalMeasurement.NoValue) ? 0 : (int) gms.measurment[0].QTdur,
							QTc = (gms.QTc == GlobalMeasurement.NoValue) ? 0 : (int) gms.QTc;

						sb.Append("\n心率：");
						sb.Append(ValueText(ventRate, " 次/分"));

						sb.Append("\nPR 间期：");
						sb.Append(ValueText(PRint, " ms"));
						sb.Append("    QRS 时限：");
						sb.Append(ValueText(QRSdur, " ms"));

						sb.Append("\nQT/QTc：");
						sb.Append(ValueText(QT, ""));
						sb.Append(" / ");
						sb.Append(ValueText(QTc, " ms"));

						sb.Append("\nP/QRS/T 电轴：");
						sb.Append(AxisText(gms.measurment[0].Paxis));
						sb.Append(" / ");
						sb.Append(AxisText(gms.measurment[0].QRSaxis));
						sb.Append(" / ");
						sb.Append(AxisText(gms.measurment[0].Taxis));
					}

					this.labelPatient.Text = sb.ToString();

					sb = new StringBuilder();

					sb.Append("出生日期：");

					ECGConversion.ECGDemographics.Date birthDate = format.Demographics.PatientBirthDate;
					if ((birthDate != null)
					&&	(birthDate.Year > 0))
					{
						sb.Append(birthDate.Year.ToString("0000"));
						sb.Append('-');
						sb.Append(birthDate.Month.ToString("00"));
						sb.Append('-');
						sb.Append(birthDate.Day.ToString("00"));
					}
					else
						sb.Append("—");

					sb.Append("\n年龄：");

					ushort ageVal;
					ECGConversion.ECGDemographics.AgeDefinition ad;

					if (format.Demographics.getPatientAge(out ageVal, out ad) == 0)
					{
						sb.Append(ageVal);
						sb.Append(' ');
						sb.Append(AgeUnitText(ad));
					}
					else
						sb.Append("—");

					sb.Append("\n性别：");
					sb.Append(GenderText(format.Demographics.Gender));
					sb.Append("\n科室：");
					sb.Append(string.IsNullOrEmpty(format.Demographics.AcqDepartment) ? "—" : format.Demographics.AcqDepartment);

					this.labelPatientSecond.Text = sb.ToString();

					DateTime dt = format.Demographics.TimeAcquisition;

					this.labelTime.Text = "检查时间：" + ((dt.Year > 1000) ? dt.ToString("yyyy-MM-dd HH:mm:ss") : "未知");

					Statements stat;

					if ((format.Diagnostics != null)
					&&	(format.Diagnostics.getDiagnosticStatements(out stat) == 0))
					{
						if ((stat.statement != null)
						&&  (stat.statement.Length > 0))
						{
							sb = new StringBuilder();

							foreach (string temp in stat.statement)
							{
								sb.Append(temp);
								sb.Append("\r\n");
							}

							string temp2 = stat.statement[stat.statement.Length-1];

							if ((temp2 != null)
							&&	!temp2.StartsWith("确认 ", StringComparison.InvariantCultureIgnoreCase)
							&&	!temp2.StartsWith("解读 ", StringComparison.InvariantCultureIgnoreCase)
							&&	!temp2.StartsWith("复核 ", StringComparison.InvariantCultureIgnoreCase))
							{
								if ((format.Demographics.OverreadingPhysician != null)
								&&	(format.Demographics.OverreadingPhysician.Length != 0))
								{
									if (stat.confirmed)
										sb.Append("确认 ");
									else if (stat.interpreted)
										sb.Append("解读 ");
									else
										sb.Append("复核 ");

									sb.Append(format.Demographics.OverreadingPhysician);

								}
								else
									sb.Append("以上内容由机器自动产生，不对任何后果负责。请遵医嘱！");
							}

							this.labelDiagnostic.Text = sb.ToString();
							this.labelDiagnostic.Visible = true;
						}
					}
					else
					{
						this.labelDiagnostic.Text = "";
						this.labelDiagnostic.Visible = false;
					}
				}
				catch
				{
					this.labelPatient.Text = "";
					this.labelPatientSecond.Text = "";
					this.labelTime.Text = "";
					this.labelDiagnostic.Text = "";
					this.menuView.Enabled = false;
					this.menuSaveFile.Enabled = false;
					this.menuSaveSystems.Enabled = false;
					this.menuClose.Enabled = false;
					this.menuPaperSpeed.Enabled = false;
					this.toolSave.Enabled = false;
					this.toolClose.Enabled = false;
					this.headerPanel.Visible = false;
					this.statusBar.Text = "打开失败（发生异常）！";

					CurrentECG = null;
				}
			}
		}

		private static string ValueText(int val, string unit)
		{
			return (val == 0) ? "—" : (val.ToString() + unit);
		}

		private static string AxisText(int axis)
		{
			return (axis == GlobalMeasurement.NoAxisValue) ? "—" : (axis.ToString() + "°");
		}

		private static string AgeUnitText(ECGConversion.ECGDemographics.AgeDefinition ad)
		{
			switch (ad)
			{
				case ECGConversion.ECGDemographics.AgeDefinition.Months:
					return "个月";
				case ECGConversion.ECGDemographics.AgeDefinition.Weeks:
					return "周";
				case ECGConversion.ECGDemographics.AgeDefinition.Days:
					return "天";
				case ECGConversion.ECGDemographics.AgeDefinition.Hours:
					return "小时";
				default:
					return "岁";
			}
		}

		private static string GenderText(ECGConversion.ECGDemographics.Sex sex)
		{
			switch (sex)
			{
				case ECGConversion.ECGDemographics.Sex.Male:
					return "男";
				case ECGConversion.ECGDemographics.Sex.Female:
					return "女";
				case ECGConversion.ECGDemographics.Sex.Unspecified:
					return "未知";
				default:
					return "—";
			}
		}

		private void menuLeadFormatRegular_Click(object sender, System.EventArgs e)
		{
			CheckLeadFormat(ECGDraw.ECGDrawType.Regular, true);
		}

		private void menuLeadFormatFourXThree_Click(object sender, System.EventArgs e)
		{
			CheckLeadFormat(ECGDraw.ECGDrawType.ThreeXFour, true);
		}

		private void menuLeadFormatFourXThreePlusOne_Click(object sender, System.EventArgs e)
		{
			CheckLeadFormat(ECGDraw.ECGDrawType.ThreeXFourPlusOne, true);
		}

		private void menuLeadFormatFourXThreePlusThree_Click(object sender, System.EventArgs e)
		{
			CheckLeadFormat(ECGDraw.ECGDrawType.ThreeXFourPlusThree, true);
		}

		private void menuLeadFormatSixXTwo_Click(object sender, System.EventArgs e)
		{
			CheckLeadFormat(ECGDraw.ECGDrawType.SixXTwo, true);
		}

		private void menuLeadFormatMedian_Click(object sender, System.EventArgs e)
		{
			CheckLeadFormat(ECGDraw.ECGDrawType.Median, true);
		}

		private void CheckLeadFormat(ECGDraw.ECGDrawType lt, bool refresh)
		{
			if (lt != _DrawType)
			{
				menuLeadFormatRegular.Checked = false;
				menuLeadFormatSixXTwo.Checked = false;
				menuLeadFormatThreeXFour.Checked = false;
				menuLeadFormatThreeXFourPlusOne.Checked = false;
				menuLeadFormatThreeXFourPlusThree.Checked = false;
				menuLeadFormatMedian.Checked = false;

				switch (lt)
				{
					case ECGDraw.ECGDrawType.Regular:
						menuLeadFormatRegular.Checked = true;
						break;
					case ECGDraw.ECGDrawType.SixXTwo:
						menuLeadFormatSixXTwo.Checked = true;
						break;
					case ECGDraw.ECGDrawType.ThreeXFour:
						menuLeadFormatThreeXFour.Checked = true;
						break;
					case ECGDraw.ECGDrawType.ThreeXFourPlusOne:
						menuLeadFormatThreeXFourPlusOne.Checked = true;
						break;
					case ECGDraw.ECGDrawType.ThreeXFourPlusThree:
						menuLeadFormatThreeXFourPlusThree.Checked = true;
						break;
					case ECGDraw.ECGDrawType.Median:
						menuLeadFormatMedian.Checked = true;
						break;
					default:
						menuLeadFormatRegular.Checked = true;

						lt = ECGDraw.ECGDrawType.Regular;
						break;
				}

				_DrawType = lt;

				if (refresh)
				{
					this.ECGViewer_Resize(null, null);

					DrawBuffer = null;

					Refresh();
				}
			}
		}

		private void SetGain(float gain)
		{
			if (Gain != gain)
			{
				Gain = gain;

				DrawBuffer = null;
			}

			Refresh();
		}

		private void menuGain1_Click(object sender, System.EventArgs e)
		{
			SetGain(5f);
		}

		private void menuGain2_Click(object sender, System.EventArgs e)
		{
			SetGain(10f);
		}

		private void menuGain3_Click(object sender, System.EventArgs e)
		{
			SetGain(20f);
		}

		private void menuGain4_Click(object sender, System.EventArgs e)
		{
			SetGain(40f);
		}

		private void menuGain8_Click(object sender, EventArgs e)
		{
			SetGain(80f);
		}

		private void menuGain16_Click(object sender, EventArgs e)
		{
			SetGain(160f);
		}

		private void ECGTimeScrollbar_Scroll(object sender, System.Windows.Forms.ScrollEventArgs e)
		{
			lock(this)
			{
				_DrawBuffer = null;
			}

			Refresh();
		}

		private void menuAnnonymize_Click(object sender, System.EventArgs e)
		{
			lock(this)
			{
				if (_CurrentECG == null)
					return;

				_CurrentECG.Anonymous();
				_DrawBuffer = null;
			}

			TopInfo(CurrentECG);

			Refresh();
		}

		private void menuDisplayInfo_Click(object sender, System.EventArgs e)
		{
			ECGDraw.DisplayInfo = menuDisplayInfo.Checked = !menuDisplayInfo.Checked;

			lock(this)
			{
				_DrawBuffer = null;
			}

			Refresh();
		}

		private void menuGridOne_Click(object sender, System.EventArgs e)
		{
			menuGridNone.Checked = false;
			menuGridOne.Checked = true;
			menuGridFive.Checked = false;

			ECGDraw.DisplayGrid = ECGDraw.GridType.OneMillimeters;

			lock(this)
			{
				_DrawBuffer = null;
			}

			Refresh();
		}

		private void menuGridFive_Click(object sender, System.EventArgs e)
		{
			menuGridNone.Checked = false;
			menuGridOne.Checked = false;
			menuGridFive.Checked = true;

			ECGDraw.DisplayGrid = ECGDraw.GridType.FiveMillimeters;

			lock(this)
			{
				_DrawBuffer = null;
			}

			Refresh();
		}

		private void menuGridNone_Click(object sender, System.EventArgs e)
		{
			menuGridNone.Checked = true;
			menuGridOne.Checked = false;
			menuGridFive.Checked = false;

			ECGDraw.DisplayGrid = ECGDraw.GridType.None;

			lock(this)
			{
				_DrawBuffer = null;
			}

			Refresh();
		}

		private CheckVersion.CheckAllowed CheckVersion_OnAllowNewVersionCheck(string title, string question)
		{
			DialogResult dr = MessageBox.Show(question, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (dr == DialogResult.Yes)
				return CheckVersion.CheckAllowed.Yes;
			else if (dr == DialogResult.No)
				return CheckVersion.CheckAllowed.No;

			return CheckVersion.CheckAllowed.Unknown;
		}

		private void CheckVersion_OnNewVersion(string title, string text, string url)
		{
			DialogResult dr = MessageBox.Show(text + "\n\nDo you wish to download the latest version right now?", title, MessageBoxButtons.YesNo, MessageBoxIcon.Information);

			if (dr == DialogResult.Yes)
			{
				ThreadPool.QueueUserWorkItem(new WaitCallback(this.LoadUrlDelayed), url);
			}
		}

		private void LoadUrlDelayed(object obj)
		{
			if ((obj != null)
			&&	(obj is string))
			{
				System.Diagnostics.Process process = null;

				try
				{
					Thread.Sleep(1500);

					process = new System.Diagnostics.Process();
					process.StartInfo.FileName = "rundll32.exe";
					process.StartInfo.Arguments = "url.dll,FileProtocolHandler " + (string)obj;
					process.StartInfo.UseShellExecute = true;
					process.Start();
					process.WaitForExit(5000);

				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString(), "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				finally
				{
					if (process != null)
						process.Dispose();
				}
			}
		}

		private void SetColors(int kind)
		{
			if (kind < 0)
			{
				kind = 0;
			}

			Color back = Color.White,
				text = Color.Black;

			if (kind == 0)
			{
				ECGDraw.GraphColor = Color.FromArgb(255, 187, 187);
				ECGDraw.GraphSecondColor = Color.FromArgb(255, 229, 229);
			}
			else if (kind == 1)
			{
				ECGDraw.GraphColor = Color.FromArgb(187, 187, 255);
				ECGDraw.GraphSecondColor = Color.FromArgb(229, 229, 255);
			}
			else if (kind == 2)
			{
				ECGDraw.GraphColor = Color.FromArgb(28, 255, 28);
				ECGDraw.GraphSecondColor = Color.FromArgb(204, 255, 204);
			}
			else if (kind == 3)
			{
				back = Color.Black;
				text = Color.Lime;

				ECGDraw.GraphColor = Color.Gray;
				ECGDraw.GraphSecondColor = Color.FromArgb(96, 96, 96);
			}

			this.menuColor1.Checked = kind == 0;
			this.menuColor2.Checked = kind == 1;
			this.menuColor3.Checked = kind == 2;
			this.menuColor4.Checked = kind == 3;

			this.ECGPanel.BackColor = back;
			this.labelPatient.ForeColor = text;
			this.labelPatientSecond.ForeColor = text;
			this.labelTime.ForeColor = text;
			this.labelDiagnostic.BackColor = back;
			this.labelDiagnostic.ForeColor = text;

			ECGDraw.BackColor = back;
			ECGDraw.SignalColor = text;
			ECGDraw.TextColor = text;

			this.DrawBuffer = null;
			this.ECGPanel.Refresh();
		}

		private void menuColor1_Click(object sender, System.EventArgs e)
		{
			SetColors(0);
		}

		private void menuColor2_Click(object sender, System.EventArgs e)
		{
			SetColors(1);
		}

		private void menuColor3_Click(object sender, System.EventArgs e)
		{
			SetColors(2);
		}

		private void menuColor4_Click(object sender, System.EventArgs e)
		{
			SetColors(3);
		}

		private void menuCaliperOff_Click(object sender, System.EventArgs e)
		{
			menuCaliperOff.Checked = true;
			menuCaliperDuration.Checked = false;
			menuCaliperBoth.Checked = false;
		}

		private void menuCaliperDuration_Click(object sender, System.EventArgs e)
		{
			menuCaliperOff.Checked = false;
			menuCaliperDuration.Checked = true;
			menuCaliperBoth.Checked = false;
		}

		private void menuCaliperBoth_Click(object sender, System.EventArgs e)
		{
			menuCaliperOff.Checked = false;
			menuCaliperDuration.Checked = false;
			menuCaliperBoth.Checked = true;
		}

		private int _Zoom = 1;
		private int _OffsetX = 0;
		private int _OffsetY = 0;
		private int _PrevX = 0;
		private int _PrevY = 0;
		private int _LineX1 = int.MinValue;
		private int _LineX2 = int.MinValue;
		private int _LineY1 = int.MinValue;
		private int _LineY2 = int.MinValue;
		private bool _RightMouseButton = false;

		private void InnerECGPanel_MouseMove(object sender, MouseEventArgs e)
		{
			if (_DrawBuffer != null)
			{
				if (e.Button == MouseButtons.Right)
				{
					_OffsetX += (_PrevX - e.X);
					_OffsetY += (_PrevY - e.Y);

					if (_OffsetX < 0)
						_OffsetX = 0;
					else if (_OffsetX > (_DrawBuffer.Width - InnerECGPanel.Width))
						_OffsetX = _DrawBuffer.Width - InnerECGPanel.Width;

					if (_OffsetY < 0)
						_OffsetY = 0;
					else if (_OffsetY > (_DrawBuffer.Height - InnerECGPanel.Height))
						_OffsetY = _DrawBuffer.Height - InnerECGPanel.Height;
				}

				using (Graphics g = Graphics.FromHwndInternal(this.InnerECGPanel.Handle))
				{
					if ((_LineX1 != int.MinValue)
					&&	(_LineX2 != int.MinValue))
					{
						if (_OffsetX < 0)
							_OffsetX = 0;
						else if (_OffsetX > (_DrawBuffer.Width - InnerECGPanel.Width))
							_OffsetX = _DrawBuffer.Width - InnerECGPanel.Width;

						if (_OffsetY < 0)
							_OffsetY = 0;
						else if (_OffsetY > (_DrawBuffer.Height - InnerECGPanel.Height))
							_OffsetY = _DrawBuffer.Height - InnerECGPanel.Height;

						g.DrawImage(_DrawBuffer, this.InnerECGPanel.DisplayRectangle, _OffsetX, _OffsetY, this.InnerECGPanel.Size.Width, this.InnerECGPanel.Size.Height, GraphicsUnit.Pixel);
					}

					if (e.Button != System.Windows.Forms.MouseButtons.Left)
					{
						_LineX1 = e.X;
						_LineY1 = e.Y;
					}

					_LineX2 = e.X;
					_LineY2 = e.Y;

					if (!menuCaliperOff.Checked)
					{
						Pen pen = new Pen(ECGDraw.TextColor);

						if (menuCaliperDuration.Checked)
						{
							if (_LineX1 != int.MinValue)
								g.DrawLine(pen, _LineX1, 0, _LineX1, InnerECGPanel.Height);

							if (_LineX2 != int.MinValue)
								g.DrawLine(pen, _LineX2, 0, _LineX2, InnerECGPanel.Height);

							// The width in ms depends on the paper speed (it was fixed at 25 mm/s before).
							this.statusBar.Text = ((_LineX1 == _LineX2) ? "按住左键拖动以测量时间" : "时间：" + Math.Round((Math.Abs(_LineX1 - _LineX2) * 1000 * ECGDraw.mm_Per_Inch) / (ECGDraw.DpiX * _PaperSpeed), 0) + " ms");
						}
						else if (menuCaliperBoth.Checked)
						{
							if ((_LineX2 != int.MinValue)
							&&  (_LineY2 != int.MinValue))
							{
								if ((_LineX1 != int.MinValue)
								&&  (_LineY1 != int.MinValue)
								&&	(_LineX1 != _LineX2)
								&&	(_LineY1 != _LineY2))
								{
									g.DrawRectangle(
										pen,
										Math.Min(_LineX1, _LineX2),
										Math.Min(_LineY1, _LineY2),
										Math.Abs(_LineX1 - _LineX2),
										Math.Abs(_LineY1 - _LineY2));

									this.statusBar.Text = "时间：" + Math.Round((Math.Abs(_LineX1 - _LineX2) * 1000 * ECGDraw.mm_Per_Inch) / (ECGDraw.DpiX * _PaperSpeed), 0) + " ms，电压："
														+ Math.Round((Math.Abs(_LineY1 - _LineY2) * 1000 * ECGDraw.mm_Per_Inch) / (ECGDraw.DpiY * _Gain), 0) + " µV";
								}
								else
								{
									g.DrawLine(pen, _LineX2, 0, _LineX2, InnerECGPanel.Height-1);
									g.DrawLine(pen, 0, _LineY2, InnerECGPanel.Width-1, _LineY2);

									this.statusBar.Text = "按住左键拖动以测量时间和电压";
								}
							}
						}

						pen.Dispose();
					}
				}
			}

			_PrevX = e.X;
			_PrevY = e.Y;
		}

		private void InnerECGPanel_MouseLeave(object sender, EventArgs e)
		{
			if (_DrawBuffer == null)
				return;

			if ((_LineX1 != int.MinValue)
			&&	(_LineX2 != int.MinValue))
			{
				if (_OffsetX < 0)
					_OffsetX = 0;
				else if (_OffsetX > (_DrawBuffer.Width - InnerECGPanel.Width))
					_OffsetX = _DrawBuffer.Width - InnerECGPanel.Width;

				if (_OffsetY < 0)
					_OffsetY = 0;
				else if (_OffsetY > (_DrawBuffer.Height - InnerECGPanel.Height))
					_OffsetY = _DrawBuffer.Height - InnerECGPanel.Height;

				using (Graphics g = Graphics.FromHwndInternal(this.InnerECGPanel.Handle))
				{
					g.DrawImage(_DrawBuffer, this.InnerECGPanel.DisplayRectangle, _OffsetX, _OffsetY, this.InnerECGPanel.Size.Width, this.InnerECGPanel.Size.Height, GraphicsUnit.Pixel);
				}

				if (!menuCaliperOff.Checked)
					this.statusBar.Text = "";

				_LineX1 = _LineX2 = int.MinValue;
				_LineY1 = _LineY2 = int.MinValue;
			}
		}

		private void InnerECGPanel_DoubleClick(object sender, EventArgs e)
		{
			if (_RightMouseButton)
			{
				ZoomIn(_PrevX, _PrevY);
			}
		}

		private void InnerECGPanel_MouseDown(object sender, MouseEventArgs e)
		{
			_RightMouseButton = (e.Button & MouseButtons.Right) == MouseButtons.Right;
		}

		private void menuZoomOut_Click(object sender, System.EventArgs e)
		{
			ZoomOut();
		}

		private void menuZoomIn_Click(object sender, System.EventArgs e)
		{
			ZoomIn(
				InnerECGPanel.Width >> 1,
				InnerECGPanel.Height >> 1);
		}

		private void ZoomOut()
		{
			if (_Zoom > 1)
			{
				menuZoomIn.Enabled = true;

				_Zoom >>= 1;
				_OffsetX = ((_OffsetX + (InnerECGPanel.Width >> 1)) >> 1) - (InnerECGPanel.Width >> 1);
				_OffsetY = ((_OffsetY + (InnerECGPanel.Height >> 1)) >> 1) - (InnerECGPanel.Height >> 1);

				if (_Zoom == 1)
					menuZoomOut.Enabled = false;

				DrawBuffer = null;
				Refresh();
			}
		}

		private void ZoomIn(int x, int y)
		{
			if (_Zoom < 4)
			{
				menuZoomOut.Enabled = true;

				_Zoom <<= 1;
				_OffsetX = ((_OffsetX + x) << 1) - (InnerECGPanel.Width >> 1);
				_OffsetY = ((_OffsetY + y) << 1) - (InnerECGPanel.Height >> 1);

				if (_Zoom == 4)
					menuZoomIn.Enabled = false;

				DrawBuffer = null;
				Refresh();
			}
			else
			{
				_Zoom = 1;
				menuZoomIn.Enabled = true;
				menuZoomOut.Enabled = false;

				_OffsetX = 0;
				_OffsetY = 0;

				DrawBuffer = null;
				Refresh();
			}
		}

		/// <summary>
		/// Selects one filter. The high-frequency band needs a high gain; leaving it goes back to 5 mm/mV.
		/// </summary>
		private void SetFilter(ToolStripMenuItem item, double bottomCutoff, double topCutoff)
		{
			foreach (ToolStripMenuItem filter in _FilterItems)
				filter.Checked = filter == item;

			_BottomCutoff = bottomCutoff;
			_TopCutoff = topCutoff;
			_Zoom = 1;
			menuZoomIn.Enabled = true;
			menuZoomOut.Enabled = false;

			if (item == menuItemHf)
				Gain = 80f;
			else if (Gain == 80f)
				Gain = 5f;

			DrawBuffer = null;
			Refresh();
		}

		private void menuFilterNone_Click(object sender, EventArgs e)
		{
			SetFilter(menuFilterNone, double.NaN, double.NaN);
		}

		private void menuFilter40Hz_Click(object sender, EventArgs e)
		{
			SetFilter(menuFilter40Hz, 0.05, 40.0);
		}

		private void menuFilterMuscle_Click(object sender, EventArgs e)
		{
			SetFilter(menuFilterMuscle, 0.05, 35.0);
		}

		private void menuItemHf_Click(object sender, EventArgs e)
		{
			SetFilter(menuItemHf, 150, 250);
		}

		private void SetPaperSpeed(float speed)
		{
			if (_PaperSpeed != speed)
			{
				_PaperSpeed = speed;
				DrawBuffer = null;
			}

			menupaperSpeed25.Checked = speed == 25f;
			menupaperSpeed50.Checked = speed == 50f;
			menupaperSpeed100.Checked = speed == 100f;
			Refresh();
		}

		private void menupaperSpeed25_Click(object sender, EventArgs e)
		{
			SetPaperSpeed(25f);
		}

		private void menupaperSpeed50_Click(object sender, EventArgs e)
		{
			SetPaperSpeed(50f);
		}

		private void menupaperSpeed100_Click(object sender, EventArgs e)
		{
			SetPaperSpeed(100f);
		}
	}
}
