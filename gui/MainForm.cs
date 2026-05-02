using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DigitalIC;
using DigitalIC.Gates;
using DigitalIC.Counters;
using DigitalIC.Adders;
using DigitalIC.ALU;

namespace DigitalIC.GUI
{
    public class MainForm : Form
    {
        private DigitalIC _currentDevice;
        private DigitalSimulation _simulation;
        
        private ComboBox deviceComboBox;
        private Label deviceInfoLabel;
        private GroupBox inputsGroupBox;
        private GroupBox outputsGroupBox;
        private Button updateButton;
        private Button resetButton;
        private Dictionary<string, CheckBox> inputCheckBoxes;
        private Dictionary<string, Label> outputLabels;

        public MainForm()
        {
            _simulation = new DigitalSimulation();
            inputCheckBoxes = new Dictionary<string, CheckBox>();
            outputLabels = new Dictionary<string, Label>();
            
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Digital IC Simulator";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Device selection
            Label deviceLabel = new Label
            {
                Text = "Select Device:",
                Location = new Point(20, 20),
                Size = new Size(100, 25)
            };

            deviceComboBox = new ComboBox
            {
                Location = new Point(130, 20),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            
            deviceComboBox.Items.AddRange(new object[]
            {
                "Inverter4049 (CMOS NOT)",
                "Inverter7404 (TTL NOT)",
                "ANDGate4081 (CMOS AND)",
                "ORGate4071 (CMOS OR)",
                "NANDGate4011 (CMOS NAND)",
                "NORGate4001 (CMOS NOR)",
                "XORGate4030 (CMOS XOR)",
                "XNORGate4077 (CMOS XNOR)",
                "Buffer4050 (CMOS Buffer)",
                "Counter74HC161 (Async Clear)",
                "Counter74HC163 (Sync Clear)",
                "HalfAdder",
                "FullAdder",
                "Adder74HC283 (4-bit)",
                "ALU74LS181"
            });
            
            deviceComboBox.SelectedIndex = 0;
            deviceComboBox.SelectedIndexChanged += DeviceComboBox_SelectedIndexChanged;

            deviceInfoLabel = new Label
            {
                Location = new Point(20, 55),
                Size = new Size(750, 25),
                Text = "No device selected"
            };

            // Inputs group
            inputsGroupBox = new GroupBox
            {
                Text = "Inputs",
                Location = new Point(20, 90),
                Size = new Size(350, 400)
            };

            // Outputs group
            outputsGroupBox = new GroupBox
            {
                Text = "Outputs",
                Location = new Point(400, 90),
                Size = new Size(350, 400)
            };

            // Buttons
            updateButton = new Button
            {
                Text = "Update Simulation",
                Location = new Point(20, 510),
                Size = new Size(150, 40)
            };
            updateButton.Click += UpdateButton_Click;

            resetButton = new Button
            {
                Text = "Reset Device",
                Location = new Point(190, 510),
                Size = new Size(150, 40)
            };
            resetButton.Click += ResetButton_Click;

            // Add controls to form
            this.Controls.Add(deviceLabel);
            this.Controls.Add(deviceComboBox);
            this.Controls.Add(deviceInfoLabel);
            this.Controls.Add(inputsGroupBox);
            this.Controls.Add(outputsGroupBox);
            this.Controls.Add(updateButton);
            this.Controls.Add(resetButton);

            // Select first device
            DeviceComboBox_SelectedIndexChanged(null, null);
        }

        private void DeviceComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selection = deviceComboBox.SelectedItem?.ToString();
            if (selection == null) return;

            _currentDevice = selection switch
            {
                "Inverter4049 (CMOS NOT)" => new Inverter4049(),
                "Inverter7404 (TTL NOT)" => new Inverter7404(),
                "ANDGate4081 (CMOS AND)" => new ANDGate4081(),
                "ORGate4071 (CMOS OR)" => new ORGate4071(),
                "NANDGate4011 (CMOS NAND)" => new NANDGate4011(),
                "NORGate4001 (CMOS NOR)" => new NORGate4001(),
                "XORGate4030 (CMOS XOR)" => new XORGate4030(),
                "XNORGate4077 (CMOS XNOR)" => new XNORGate4077(),
                "Buffer4050 (CMOS Buffer)" => new Buffer4050(),
                "Counter74HC161 (Async Clear)" => new Counter74HC161(),
                "Counter74HC163 (Sync Clear)" => new Counter74HC163(),
                "HalfAdder" => new HalfAdder(),
                "FullAdder" => new FullAdder(),
                "Adder74HC283 (4-bit)" => new Adder74HC283(),
                "ALU74LS181" => new ALU74LS181(),
                _ => _currentDevice
            };

            if (_currentDevice != null)
            {
                _simulation.AddDevice(_currentDevice);
                deviceInfoLabel.Text = $"Device: {_currentDevice.GetState().Name} | Family: {_currentDevice.Family} | Delay: {_currentDevice.PropagationDelayNs}ns";
                BuildInputControls();
                BuildOutputControls();
            }
        }

        private void BuildInputControls()
        {
            inputsGroupBox.Controls.Clear();
            inputCheckBoxes.Clear();

            var state = _currentDevice.GetState();
            int y = 25;

            foreach (var input in state.Inputs)
            {
                Label label = new Label
                {
                    Text = input.Key + ":",
                    Location = new Point(15, y),
                    Size = new Size(60, 25)
                };

                CheckBox checkBox = new CheckBox
                {
                    Location = new Point(85, y),
                    Size = new Size(20, 25),
                    Checked = input.Value
                };

                inputCheckBoxes[input.Key] = checkBox;
                checkBox.CheckedChanged += (s, e) => _currentDevice.SetInput(input.Key, checkBox.Checked);

                inputsGroupBox.Controls.Add(label);
                inputsGroupBox.Controls.Add(checkBox);

                y += 35;
            }
        }

        private void BuildOutputControls()
        {
            outputsGroupBox.Controls.Clear();
            outputLabels.Clear();

            var state = _currentDevice.GetState();
            int y = 25;

            foreach (var output in state.Outputs)
            {
                Label label = new Label
                {
                    Text = output.Key + ":",
                    Location = new Point(15, y),
                    Size = new Size(60, 25)
                };

                Label valueLabel = new Label
                {
                    Text = output.Value ? "1 (HIGH)" : "0 (LOW)",
                    Location = new Point(85, y),
                    Size = new Size(100, 25),
                    ForeColor = output.Value ? Color.Green : Color.Red
                };

                outputLabels[output.Key] = valueLabel;

                outputsGroupBox.Controls.Add(label);
                outputsGroupBox.Controls.Add(valueLabel);

                y += 35;
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (_currentDevice == null) return;

            _simulation.Step();
            UpdateOutputDisplay();
        }

        private void UpdateOutputDisplay()
        {
            var state = _currentDevice.GetState();

            foreach (var output in state.Outputs)
            {
                if (outputLabels.ContainsKey(output.Key))
                {
                    outputLabels[output.Key].Text = output.Value ? "1 (HIGH)" : "0 (LOW)";
                    outputLabels[output.Key].ForeColor = output.Value ? Color.Green : Color.Red;
                }
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            if (_currentDevice == null) return;

            _currentDevice.Reset();
            
            // Update input checkboxes to match reset state
            var state = _currentDevice.GetState();
            foreach (var input in state.Inputs)
            {
                if (inputCheckBoxes.ContainsKey(input.Key))
                {
                    inputCheckBoxes[input.Key].Checked = input.Value;
                }
            }

            UpdateOutputDisplay();
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
