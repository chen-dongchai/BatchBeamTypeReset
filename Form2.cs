using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Autodesk.Revit.UI.Selection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;


namespace BatchTypeReset
{
    public partial class Form2 : System.Windows.Forms.Form         //根据parameters生成对应的标签和输入框，，获得parameters
    {                                       // 吧生成的对应的标签和输入框数值，生成新的List传出
        private Element _type;
        private ParameterSet _parameters;
        private List<System.Windows.Forms.TextBox> _textBox = new List<System.Windows.Forms.TextBox> ();
        private Dictionary<System.Windows.Forms.TextBox, System.Windows.Forms.ComboBox> _parametercontrol = new Dictionary<System.Windows.Forms.TextBox, System.Windows.Forms.ComboBox>();
        private List<string> _alltypenames = new List<string>();
        private List<ForgeTypeId> _paraunitIds = new List<ForgeTypeId> ();
        List<string> _paraunitstrings = new List<string> ();
        public Form2()
        {
            InitializeComponent();
        }
        public void GetAllTypeName(List<string> strings)
        {
            _alltypenames.Clear ();
            _alltypenames = strings;
        }
        public void GetParameterSet(ParameterSet parameters,Element elementtype)
        {
            _textBox.Clear ();
            _parameters = parameters;
            _type = elementtype;
            
        }
        public void GenerateLab()
        {
            //根据parameters生成对应的标签和输入框
            int y = 40;
            Label namelbl = new Label();
            namelbl.Text = "Name";
            namelbl.Location = new System.Drawing.Point(10, y);
            namelbl.AutoSize = true;

            System.Windows.Forms.TextBox nametxt = new System.Windows.Forms.TextBox();  //不能全部生成，要添加筛选条件
            nametxt.Location = new System.Drawing.Point(250, y);
            nametxt.Width = 300;

            nametxt.Text = _type.Name;
            nametxt.Tag = "Name";

            flowLayoutPanel1.Controls.Add(namelbl);
            flowLayoutPanel1.Controls.Add(nametxt);

            _textBox.Add(nametxt);

            List<ForgeTypeId> paraunitsid = new List<ForgeTypeId>();  //所有存在的单位的 Id ，（可以在其中加入通用单位
            List<string> paraunitsstring = new List<string>(); // 所有存在的单位的string名，（同样检索并加入
            List<ForgeTypeId> usualunitids = new List<ForgeTypeId> { UnitTypeId.Millimeters, UnitTypeId.Centimeters, UnitTypeId.Meters, UnitTypeId.Feet, UnitTypeId.Inches };
            foreach (ForgeTypeId unitid in usualunitids)
            {
                paraunitsid.Add((unitid));
                paraunitsstring.Add(LabelUtils.GetLabelForUnit(unitid));
            }

            foreach (Parameter para in _parameters)
            {
                if ( para.IsReadOnly == false && para.StorageType == StorageType.Double && UnitUtils.IsMeasurableSpec(para.Definition.GetDataType()))
                {
                    if (para.Definition.ParameterGroup == BuiltInParameterGroup.PG_STRUCTURAL_ANALYSIS)
                        continue;
                    if (!paraunitsid.Contains(para.GetUnitTypeId()))
                    {
                        paraunitsid.Add(para.GetUnitTypeId());
                    }
                    if(!paraunitsstring.Contains(LabelUtils.GetLabelForUnit(para.GetUnitTypeId())))
                    {
                        paraunitsstring.Add(LabelUtils.GetLabelForUnit(para.GetUnitTypeId()));
                    }
                    
                }
            }
            //在此处加入通用单位id和名称
            //先创建通用id的list
            
            _paraunitIds = paraunitsid;
            _paraunitstrings = paraunitsstring;

            foreach (Parameter para in _parameters)
            {
                if( para.IsReadOnly == false && para.StorageType == StorageType.Double && UnitUtils.IsMeasurableSpec(para.Definition.GetDataType()))
                {
                    if (para.Definition.ParameterGroup == BuiltInParameterGroup.PG_STRUCTURAL_ANALYSIS)
                        continue;
                    string labname = para.Definition.Name;     


                    Label lbl = new Label();
                    lbl.Text = labname ;
                    lbl.Location = new System.Drawing.Point(10, y);
                    lbl.AutoSize = true;

                    System.Windows.Forms.TextBox txt = new System.Windows.Forms.TextBox();  //不能全部生成，要添加筛选条件
                    txt.Location = new System.Drawing.Point(250, y);
                    txt.Width = 100;
                    string[] strings = para.AsValueString().Split(' ', '°');
                    txt.Text = strings[0];    
                    txt.Tag = para.Definition.Name;

                    System.Windows.Forms.ComboBox cmb = new System.Windows.Forms.ComboBox();
                    cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                    object[] objects = _paraunitstrings.ToArray();          //重要bug！！！切换单位是否会真的影响到？不会影响！！！未关联！
                    cmb.Items.AddRange( objects);   
                    foreach (string unitstring in _paraunitstrings)
                    {
                        if(unitstring == LabelUtils.GetLabelForUnit(para.GetUnitTypeId()))
                        {
                            cmb.SelectedIndex=_paraunitstrings.IndexOf(unitstring);
                        }
                    }

                    flowLayoutPanel1.Controls.Add(lbl);
                    flowLayoutPanel1.Controls.Add(txt);
                    flowLayoutPanel1 .Controls.Add(cmb);

                    _parametercontrol.Add(txt,cmb);
                    _textBox.Add(txt);
                    y += 30;
                }
                
            }

        }
        public Dictionary<string, string> GetUserWrite()
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            
            foreach (System.Windows.Forms.TextBox txt in _textBox)
            {
                string key = txt.Tag as string;
                
                dict.Add(key, txt.Text);
                
            }
            return dict;
        }
        public Dictionary<string,ForgeTypeId> GetUserchooseedUnit()
        {
            Dictionary<string, ForgeTypeId> dic = new Dictionary<string, ForgeTypeId> { };

            foreach(System.Windows.Forms.TextBox txt in _textBox)
            {
                if(txt.Tag as string != "Name")
                {
                    foreach (Parameter para in _parameters)
                    {
                        if(para.Definition.Name == txt.Tag as string)
                        {
                            System.Windows.Forms.ComboBox cmb = _parametercontrol[txt];
                            string selectedunit = cmb.SelectedItem as string;
                            
                            foreach(ForgeTypeId id in _paraunitIds)
                            {
                                if (LabelUtils.GetLabelForUnit(id) == selectedunit)
                                {
                                    dic.Add(txt.Tag as string, id);
                                    break;
                                }
                            }
                               //这里不应该返回参数的单位id，应该返回下拉框的值对应的单位id
                        }
                    }
                }
                
            }
            return dic;

        }
        

        private void finishwrite_Click(object sender, EventArgs e)
        {
            //在此处先进行对数据的异常处理
            foreach (System.Windows.Forms.TextBox txt in _textBox)
            {
                if(txt.Tag as string != "Name")
                {
                    try
                    {
                        double.Parse(txt.Text);
                    }
                    catch (FormatException)
                    {
                        TaskDialog.Show("Error", "除名称外，其他参数仅支持数字");
                        return;
                    }
                }
                
            }
            this.DialogResult= DialogResult.OK;
            Close();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
