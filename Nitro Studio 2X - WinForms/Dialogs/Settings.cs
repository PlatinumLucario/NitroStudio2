using NAudio.CoreAudioApi;
using NAudio.Midi;
using NAudio.Wave;
using NAudio.Wave.Alsa;
using NitroStudio2X.Core;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NitroStudio2
{
    public partial class Settings : Form
    {
        Configuration config;
        List<string> devices = new List<string>();
        public Settings(Configuration c)
        {
            config = c;
            InitializeComponent();
        }

        private void comboExport_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void comboImport_SelectionChangeCommitted(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void writeNames_CheckedChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            btnOk.Enabled = true;
            Global.c.Settings["importTool"] = comboImport.Text.Replace(" ", "");
            Global.c.Settings["exportTool"] = comboExport.Text.Replace(" ", "");
            Global.c.Settings["pcmImportFormat"] = comboEncoding.Text.Replace("IMA-", "").ToLower();
            Global.c.Settings["writeNames"] = writeNames.Checked.ToString();
            Global.c.Settings["checkForUpdates"] = checkForUpdatesBtn.Checked.ToString();

            Global.c.Settings["inputMidiDevice"] = cbMidiInput.SelectedIndex.ToString();
            Global.c.Settings["outputWaveDevice"] = devices[cbWaveOutput.SelectedIndex];

            if (comboHeap.SelectedIndex == 0)
            {
                Global.c.Settings["viewHeap"] = "hex";
            }
            else
            {
                Global.c.Settings["viewHeap"] = "dec";
            }
            Global.c.Settings["showVirtualPiano"] = virtualPiano.Checked.ToString();

            Global.c.WriteConfig();
            btnApply.Enabled = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                MMDeviceEnumerator MMdevEnum = new MMDeviceEnumerator();
                foreach (MMDevice device in MMdevEnum.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.All))
                {
                    cbWaveOutput.Items.Add(device.FriendlyName + " (" + device.State + ")");
                    devices.Add(device.ID);
                }
            }
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                IReadOnlyList<AlsaDeviceInfo> Devices = AlsaDeviceEnumerator.GetPlaybackDevices();
                foreach (var device in Devices)
                {
                    cbWaveOutput.Items.Add(device.Description + " (" + device.Name + ")");
                    devices.Add(device.Name);
                }
            }
            if (cbWaveOutput.Items.Count < 1)
            {
                cbWaveOutput.Text = "None Avalible";
                cbWaveOutput.Enabled = false;
            }

            for (int i = 0; i < MidiIn.NumberOfDevices; i++)
            {
                MidiInCapabilities deviceInfo = MidiIn.DeviceInfo(i);
                cbMidiInput.Items.Add(deviceInfo.ProductName);
            }
            if (cbMidiInput.Items.Count < 1)
            {
                cbMidiInput.Text = "None Avalible";
                cbMidiInput.Enabled = false;
            }

            writeNames.Checked = bool.Parse(config.Settings["writeNames"]);
            virtualPiano.Checked = bool.Parse(config.Settings["showVirtualPiano"]);
            checkForUpdatesBtn.Checked = bool.Parse(config.Settings["checkForUpdates"]);
            switch (config.Settings["importTool"])
            {
                case "NitroStudio":
                    comboImport.SelectedText = "Nitro Studio";
                    comboImport.Text = "Nitro Studio";
                    break;
                case "Midi2Sseq":
                    comboImport.SelectedText = "Midi2Sseq";
                    comboImport.Text = "Midi2Sseq";
                    break;
                case "NintendoTools":
                    comboImport.SelectedText = "Nintendo Tools";
                    comboImport.Text = "Nintendo Tools";
                    break;
            }

            switch (config.Settings["pcmImportFormat"])
            {
                case "pcm8":
                    comboEncoding.SelectedText = "PCM8";
                    comboEncoding.Text = "PCM8";
                    break;
                case "pcm16":
                    comboEncoding.SelectedText = "PCM16";
                    comboEncoding.Text = "PCM16";
                    break;
                case "adpcm":
                    comboEncoding.SelectedText = "IMA-ADPCM";
                    comboEncoding.Text = "IMA-ADPCM";
                    break;
            }

            int x = 0;
            if (cbWaveOutput.Items.Count >= 1)
            {
                foreach (var s in devices)
                {
                    if (s == config.Settings["outputWaveDevice"])
                    {
                        cbWaveOutput.SelectedIndex = x;
                    }
                    x++;
                }
            }


            if (cbMidiInput.Items.Count >= 1)
            {
                cbMidiInput.SelectedIndex = int.Parse(config.Settings["inputMidiDevice"]);
            }

            if (config.Settings["viewHeap"] == "hex")
            {
                comboHeap.SelectedIndex = 0;
            }
            else
            {
                comboHeap.SelectedIndex = 1;
            }

            switch (config.Settings["exportTool"])
            {
                case "NitroStudio":
                    comboExport.SelectedText = "Nitro Studio";
                    comboExport.Text = "Nitro Studio";
                    break;
                case "Sseq2Midi":
                    comboExport.SelectedText = "Sseq2Midi";
                    comboExport.Text = "Sseq2Midi";
                    break;
            }
            btnApply.Enabled = false;
            btnOk.Enabled = true;
        }

        private void cbMidiInput_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void cbWaveOutput_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void comboImport_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void comboExport_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void comboHeap_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void virtualPiano_CheckedChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void comboEncoding_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }

        private void checkForUpdatesBtn_CheckedChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = false;
            btnApply.Enabled = true;
        }
    }
}
