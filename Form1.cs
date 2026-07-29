using Autodesk.Revit.Attributes;
using Autodesk.Revit.Creation;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using BatchTypeReset;
using EventHandlerCommand;
using ExternalCommand;
using RevitCommand;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BatchTypeReset
{
    
    public partial class Form1 : System.Windows.Forms.Form
    {
        private Autodesk.Revit.DB.Document _doc;
        private AllCommands _allCommands;
        private HandlerCommand _handler;
        private ExternalEvent _externalevent;
        private SelectedShow _showhandler;
        private ExternalEvent _showexternalEvent;
        private StraightChange _changehandler;
        private ExternalEvent _straightchange;
        private List<ElementId> _allelementids;

        private List<ElementId> _alllevelids;
        private bool _islevelcheck=false;
        private List<ElementId> _requirelevelids = new List<ElementId> { };

        private List<ElementId> _alltypeids;
        private List<string> _alltypenames;
        private bool _istypecheck=false;
        private List<ElementId> _requiretypeids = new List<ElementId> { };

        private bool _iskeywordcheck=false;

        private List<ElementId> _checkedbeamids = new List<ElementId> { };
        private Dictionary<string,string> _userdic = new Dictionary<string,string>();
        private Dictionary<string,ForgeTypeId> _userunit = new Dictionary<string,ForgeTypeId>();
        private ElementId _choosedtypeid;
        public Form1()
        {
            InitializeComponent();
            

            // 明确绑定事件处理器（沙雕Designer 没有自动绑定）
            typelist.ItemCheck += new ItemCheckEventHandler(typelist_ItemCheck);
            floorlist.ItemCheck += new ItemCheckEventHandler(floorlist_ItemCheck);
            checkedtypelist.ItemCheck += new ItemCheckEventHandler(checkedtypelist_ItemCheck);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            List<ElementId> finalcheckedids = new List<ElementId>();
            List<ElementId> levelcheckedids = new List<ElementId>();
            List<ElementId> typecheckedids = new List<ElementId>();
            List<ElementId> keywordcheckedids = new List<ElementId>();
            if (_islevelcheck == true)
            {
                levelcheckedids = _allCommands.LevelCheck(_allelementids, _requirelevelids);

            }
            if(_istypecheck == true)
            {
                
                typecheckedids = _allCommands.TypeCheck(_allelementids, _requiretypeids);
            }
            if (_iskeywordcheck == true)
            {
                keywordcheckedids = _allCommands.KeyWordCheck(_allelementids, keywordtxt.Text);
            }

            if (_iskeywordcheck ==true|| _istypecheck ==true|| _islevelcheck== true)
            {
                if (_islevelcheck ==true && _iskeywordcheck == true && _istypecheck ==true )
                {
                    finalcheckedids = _allCommands.GetSameIds(levelcheckedids,typecheckedids,keywordcheckedids);
                }
                else if (_istypecheck == true && _iskeywordcheck==true)
                {
                    finalcheckedids = _allCommands.GetSameIds(typecheckedids,keywordcheckedids);
                }
                else if (_istypecheck == true&& _islevelcheck== true)
                {
                    finalcheckedids = _allCommands.GetSameIds(typecheckedids, levelcheckedids);
                }
                else if (_islevelcheck==true && _iskeywordcheck== true)
                {
                    finalcheckedids = _allCommands.GetSameIds(levelcheckedids, keywordcheckedids);
                }
                else if(_islevelcheck == true) { finalcheckedids = levelcheckedids; }
                else if (_iskeywordcheck == true) {finalcheckedids = keywordcheckedids; }
                else if (_istypecheck == true) { finalcheckedids = typecheckedids; }
                _checkedbeamids = finalcheckedids;
            }
            if (_checkedbeamids != null)
            {
                string parasfullnames = "";
                
                foreach (ElementId elementId in _allelementids)
                {
                    Element element = _doc.GetElement(elementId);
                    Parameter para = element.get_Parameter(BuiltInParameter.ELEM_FAMILY_AND_TYPE_PARAM);
                    if (!parasfullnames.Contains(para.AsValueString()))
                    {
                        parasfullnames += $",{para.AsValueString()}";
                    }
                }

                checkedtypelist.Items.Clear();
                checkedtypelist.BeginUpdate();
                foreach (string fullname in parasfullnames.Split(','))
                {
                    if (string.IsNullOrEmpty(fullname) || fullname== "")
                    {
                        continue;
                    }
                    checkedtypelist.Items.Add(fullname);
                }
                checkedtypelist.EndUpdate();
                checkedtypelist.Enabled = true;

                _showhandler.GetSelectedId(_checkedbeamids);
                _showexternalEvent.Raise();

            }

        }
        private void checkedtypelist_ItemCheck(Object sender, ItemCheckEventArgs e)
        {

            // 在点击按钮之后再读取勾选的数量并提示，如果数量只用一个则赋值，此处应该不需要什么代码，仅需编写按钮点击时

        }
        private void fliterchoose_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void connewB_TextChanged(object sender, EventArgs e)
        {

        }

        private void levelcheck_CheckedChanged(object sender, EventArgs e)
        {

            if (levelcheck.Checked == true)
            {

                floorlist.BeginUpdate();
                floorlist.Items.Clear();
                foreach (ElementId id in _alllevelids)
                {
                    Level level = _doc.GetElement(id) as Level;

                    floorlist.Items.Add(level.Name,false);
                }
                floorlist.EndUpdate();
                floorlist.Enabled = true;
                if (_requirelevelids != null)
                {
                    _requirelevelids.Clear();
                }
                _islevelcheck = true;
            }
            else
            {
                floorlist.Enabled = false;
                if (_requirelevelids != null)
                {
                    _requirelevelids.Clear();
                }

                floorlist.Items.Clear();
                _islevelcheck =false;
            }
        }
        private void floorlist_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            string itemName = floorlist.Items[e.Index].ToString();
            if (e.NewValue == CheckState.Checked)
            {
                foreach (ElementId id in _alllevelids)
                {
                    Level level = _doc.GetElement(id) as Level;
                    
                    if (level.Name == itemName && !(_requirelevelids.Contains(id)))
                    {
                        _requirelevelids.Add(id);
                        break;
                    }
                }
            }
            else if (e.NewValue == CheckState.Unchecked)
            {
                foreach (ElementId id in _alllevelids)
                {
                    Level level= _doc.GetElement(id) as Level;
                    
                    if (level.Name == itemName && _requirelevelids.Contains(id))
                    {
                        _requirelevelids.Remove(id);
                        break;
                    }
                }
            }
        }
        public void GetNeed(Autodesk.Revit.DB.Document doc, HandlerCommand handler,ExternalEvent externalevent,SelectedShow showhandler,ExternalEvent showexternalevent,StraightChange changehandler,ExternalEvent straightchange)
        {
            _doc = doc;
            AllCommands allCommands = new AllCommands();
            _allCommands = allCommands;
            this._handler = handler;
            this._externalevent = externalevent;

            _showhandler = showhandler;
            _showexternalEvent = showexternalevent;

            _changehandler = changehandler;
            _straightchange=straightchange;
            allCommands.InDoc(_doc);
            _allelementids = allCommands.GetAllBeamId();
            _alltypeids = allCommands.GetAllTypeIds();
            _alltypenames = allCommands.GetAllTypeName(_alltypeids);

            _alllevelids = allCommands.GetAllLevelIds();
            floorlist.Enabled = false;
            typelist.Enabled = false;
            checkedtypelist.Enabled = false;
        }

        private void floorlist_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void typecheck_CheckedChanged(object sender, EventArgs e)
        {
            if (typecheck.Checked == true)
            {
                typelist.BeginUpdate();
                typelist.Items.Clear();
                foreach (ElementId id in _alltypeids)
                {
                    Element element =_doc.GetElement(id);
                    ElementType elementtype = element as ElementType;
                    
                    typelist.Items.Add($"{elementtype.FamilyName}:{element.Name}");

                }
                typelist.EndUpdate();
                typelist.Enabled = true;
                if (_requiretypeids != null)
                {
                    _requiretypeids.Clear();
                }
                _istypecheck = true;
            }
            else
            {
                typelist.Enabled = false;
                typelist.Items.Clear();
                if (_requiretypeids != null)
                {
                    _requiretypeids.Clear();
                }
                
                _istypecheck = false;
            }
        }
        private void typelist_ItemCheck(Object sender,ItemCheckEventArgs e)
        {
            string typeName = typelist.Items[e.Index].ToString();
            if (e.NewValue == CheckState.Checked)
            {
                foreach (ElementId id in _alltypeids)
                {
                    Element element =_doc.GetElement(id);
                    ElementType elementtype = element as ElementType;
                    if (element != null && $"{elementtype.FamilyName}:{element.Name}" == typeName && !(_requiretypeids.Contains(id)))
                    {
                        _requiretypeids.Add(id);
                        break;
                    }
                }
            }
            else if (e.NewValue == CheckState.Unchecked)
            {
                foreach (ElementId id in _alltypeids)
                {
                    Element element = _doc.GetElement(id);
                    ElementType elementtype = element as ElementType;
                    if (element != null && $"{elementtype.FamilyName}:{element.Name}" == typeName && _requiretypeids.Contains(id))
                    {
                        _requiretypeids.Remove(id);
                        break;
                    }
                }
            }
        }

        private void keywordcheck_CheckedChanged(object sender, EventArgs e)
        {
            if (keywordcheck.Checked == true)
            {
                _iskeywordcheck = true;
            }
            else
            {
                _iskeywordcheck = false;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {

        }

        private void typechoose_Click(object sender, EventArgs e)
        {
            if(checkedtypelist.CheckedItems.Count >1)
            {
                TaskDialog.Show("Error", "仅可选择一个类型作为模板");
            }
            if(checkedtypelist.CheckedItems.Count == 0) 
            {
                TaskDialog.Show("Error", "请先获取梁并选择一个类型作为模板");
            }
            if (checkedtypelist.CheckedItems.Count ==1 )
            {
               
                ElementId choosedtypeid = ElementId.InvalidElementId;   //?????

                string choosedtypeName = checkedtypelist.CheckedItems[0].ToString();
                
                foreach (ElementId elementId in _allelementids)
                {
                    Element element = _doc.GetElement(elementId);
                    Parameter para = element.get_Parameter(BuiltInParameter.ELEM_FAMILY_AND_TYPE_PARAM);
                    string fullname = para.AsValueString();
                    if(fullname == choosedtypeName)
                    {
                        choosedtypeid = element.GetTypeId();
                        break;
                    }
                } //已经获得了要复制的类型的id——得到parameters--创建form2的实例——传入数据
                _choosedtypeid = choosedtypeid;
                
                
                
            }
        }
        

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void resetwork_Click(object sender, EventArgs e)
        {
            if (_choosedtypeid == null)
            {
                TaskDialog.Show("Error", "请先点击确认选择");
                return;
            }
            //根据得到的字典还有typeid，采用EventHanlder的方法进行实际的复制和类型转换，
            Element typeelement = _doc.GetElement(_choosedtypeid);
            ParameterSet parameters = typeelement.Parameters;

            Form2 form2 = new Form2();
            Element elementtype = _doc.GetElement(_choosedtypeid);
            form2.GetAllTypeName(_alltypenames);
            form2.GetParameterSet(parameters, elementtype);           //得到类型id，生成对应的各个参数的框，把用户输入的数据传出
            form2.GenerateLab();
            //让form2生成列表和对话框
            form2.ShowDialog();

            if (form2.DialogResult == DialogResult.OK)
            {
                _userdic = form2.GetUserWrite();
                _userunit = form2.GetUserchooseedUnit();
            }
            _handler.GetNeed(_userunit,_userdic,_checkedbeamids,_choosedtypeid,_alltypenames);
            _externalevent.Raise();
            
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void straightchange_Click(object sender, EventArgs e)
        {
            //直接将选中的梁的类型替换，需要参数有 所有选中的梁， 目标类型id 另一个IExternaleventhandler接口实现
            if (_choosedtypeid == null)
            {
                TaskDialog.Show("Error", "请先点击确认选择");
                return;
            }
            _changehandler.GetNeed(_checkedbeamids, _choosedtypeid);
            _straightchange.Raise();
        }
    }
    
}
namespace RevitCommand
{
    [Transaction(TransactionMode.Manual)]
    public class Revitwork : IExternalCommand
    {
        public Result Execute(ExternalCommandData command,ref String message,ElementSet elements)
        {
            Autodesk.Revit.DB.Document doc = command.Application.ActiveUIDocument.Document;

            HandlerCommand handler = new HandlerCommand();
            ExternalEvent externalEvent = ExternalEvent.Create(handler);

            SelectedShow showhandler = new SelectedShow();
            ExternalEvent showexternalEvent = ExternalEvent.Create(showhandler);

            StraightChange changehandler = new StraightChange();
            ExternalEvent straightchange = ExternalEvent.Create(changehandler);

            Form1 form = new Form1();
            form.GetNeed(doc,handler,externalEvent,showhandler,showexternalEvent,changehandler,straightchange);
            form.Show();

            return Result.Succeeded;
        }
    }
}

namespace ExternalCommand
{
    public class AllCommands
    {
        private Autodesk.Revit.DB.Document _doc; 
        private List<ElementId> _allbeamids;
        public void InDoc(Autodesk.Revit.DB.Document doc)
        {
            _doc = doc;
        }
        public List<ElementId> GetAllBeamId()
        {
            FilteredElementCollector collector = new FilteredElementCollector(_doc);
            ICollection<Element> elements = collector.
                OfCategory(BuiltInCategory.OST_StructuralFraming)
                .OfClass(typeof(FamilyInstance)).ToElements();
            List<FamilyInstance> typeins = new List<FamilyInstance>();
            foreach (Element element in elements)
            {

                typeins.Add(element as FamilyInstance);                 //所有框架实例
            }
            List<ElementId> allbeamids = new List<ElementId>();
            foreach (Element element in typeins)
            {
                FamilyInstance instance = element as FamilyInstance;
                if (instance != null && instance.StructuralType == Autodesk.Revit.DB.Structure.StructuralType.Beam)
                {
                    allbeamids.Add(element.Id);
                }
            }
            _allbeamids = allbeamids;
            return allbeamids;            //所有梁实例的Id
        }
        public List<ElementId> GetAllLevelIds()
        {
            List<ElementId> levelids = new List<ElementId> { };
            foreach (ElementId id in _allbeamids)
            {
                FamilyInstance instance = _doc.GetElement(id) as FamilyInstance;
                Parameter para = instance.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
                ElementId levelrefid = para.AsElementId();
                if (!levelids.Contains(levelrefid))
                {
                    levelids.Add(levelrefid);
                }
            }
            return levelids;     //所有level的id
        }
        public List<ElementId> GetAllTypeIds()
        {
            
            List<FamilyInstance> instances = new List<FamilyInstance>();
            foreach (ElementId elementid in _allbeamids)
            {
                FamilyInstance instance = _doc.GetElement(elementid) as FamilyInstance;
                instances.Add(instance);
            }
            List<ElementId> alltypes = new List<ElementId>();
            foreach (FamilyInstance instance in instances)
            {
                if (instance != null && !(alltypes.Contains(instance.GetTypeId())))
                {
                    alltypes.Add(instance.GetTypeId());
                }
            }
            return alltypes;       //所有梁类型的id
        }
        public List<ElementId> LevelCheck(List<ElementId> elementIds,List<ElementId> levelids)         //输入实例id和勾选的levelid
        {
            List<ElementId> checkedElementIds = new List<ElementId>();
            foreach (ElementId elementid in elementIds)
            {
                Parameter para = _doc.GetElement(elementid).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
                ElementId levelid = para.AsElementId();
                if (levelids.Contains(levelid))
                {
                    checkedElementIds.Add(elementid);
                }
            }
            return checkedElementIds;   //返回实例id
        }
        public List<ElementId> TypeCheck(List<ElementId> elementIds, List<ElementId> typeids)    //输入实例id和选择的类型id
        {
            List<ElementId> checkedtypes = new List<ElementId>();
            foreach (ElementId elementid in elementIds)
            {
                
                Element element = _doc.GetElement(elementid);
                FamilyInstance instance = element as FamilyInstance;

                if(typeids.Contains(instance.GetTypeId()))
                {
                    checkedtypes.Add(elementid);
                }
            }
            return checkedtypes;    // 返回符合的实例id
        }
        public List<ElementId> KeyWordCheck(List<ElementId> elementIds,string keyword) //输入实例id 和 关键词
        {
            List<ElementId> keywordcheckedid = new List<ElementId>(); 
            foreach (ElementId elementid in elementIds)
            {
                Element element =_doc.GetElement(_doc.GetElement(elementid).GetTypeId());

                string elementName = element.Name;
                if (elementName.Contains(keyword))
                {
                    keywordcheckedid.Add(elementid);
                }

            }
            return keywordcheckedid;
        }
        public List<ElementId> GetSameIds(List<ElementId> typecheckedids, List<ElementId> levelcheckedids, List<ElementId> keywordcheckedids)
        {
            List<ElementId> finalcheckedids = new List<ElementId>();
            foreach(ElementId elementid in _allbeamids)
            {
                if (levelcheckedids.Contains(elementid) && keywordcheckedids.Contains(elementid) && typecheckedids.Contains(elementid))
                {
                    finalcheckedids.Add(elementid);
                }
            }
            return finalcheckedids;
        }
        public List<ElementId> GetSameIds(List<ElementId> firstcheckedids,List<ElementId> secondcheckedids)
        {
            List<ElementId> finalcheckedids = new List<ElementId>();
            foreach (ElementId elementid in _allbeamids)
            {
                if (secondcheckedids.Contains(elementid) && firstcheckedids.Contains(elementid))
                {
                    finalcheckedids.Add(elementid);
                }
            }
            return finalcheckedids;
        }
        public ParameterSet GetParameters(ElementId typeid)
        {
            Element element = _doc.GetElement(typeid);
            ParameterSet parameters = element.Parameters;

            return parameters;
        }
        public List<string> GetAllTypeName(List<ElementId> alltypeid)
        {
            List<string> strings = new List<string>();
            foreach(ElementId elementid in alltypeid)
            {
                FamilySymbol familySymbol =_doc.GetElement(elementid) as FamilySymbol;
                strings.Add(familySymbol.Name);
            }
            return strings;
        }
        
    }
    
}
namespace EventHandlerCommand
{
    public class HandlerCommand : IExternalEventHandler
    {
        private Dictionary<string,string> _userdic = new Dictionary<string,string>();
        private Dictionary<string,ForgeTypeId> _userunit = new Dictionary<string,ForgeTypeId>();
        private ElementId _typeId;
        private List<ElementId> _checkedelementids;
        public void Execute(UIApplication app)
        {
            //需要type的id还有参数和数据的列表或者字典        复制类型    给新类型赋值

            if (_userdic.Count==0 || _userunit.Count==0 || _typeId == null)
            {
                TaskDialog.Show("Error", "请先选择并确认类型参数");
            }
            Autodesk.Revit.DB.Document doc = app.ActiveUIDocument.Document;
            using (Transaction trans = new Transaction(doc, "duplicate and reset"))
            {
                trans.Start();
                FamilySymbol elementType = doc.GetElement(_typeId) as FamilySymbol; //  选择的模板类型在这
                string newName = _userdic["Name"];

                Element element = doc.GetElement(_typeId);
                FamilySymbol newtype = elementType.Duplicate(newName) as FamilySymbol;

                //如果名称相同并且参数相同无变化，就直接替换成对应的类型而不是新建

                foreach (Parameter para in newtype.Parameters)
                {
                    if (para.Definition.Name != "Name" && _userdic.ContainsKey(para.Definition.Name) && _userunit.ContainsKey(para.Definition.Name))
                    {
                        string truevaluestring = para.AsValueString().Split(' ', '°')[0];
                        double oldvalue = double.Parse(truevaluestring);
                        double newvalue = double.Parse(_userdic[para.Definition.Name]);

                        ForgeTypeId unitchoosed = _userunit[para.Definition.Name];

                        double unitsuitvalue = UnitUtils.ConvertToInternalUnits(newvalue, unitchoosed);   //这一行容易静默报错
                        para.Set(unitsuitvalue);
                    }
                }
                ElementId newid = newtype.Id;

                newtype.Activate();
                foreach (ElementId id in _checkedelementids)
                {
                    FamilyInstance instance = doc.GetElement(id) as FamilyInstance;
                    instance.ChangeTypeId(newid);
                }
                trans.Commit();   // 需要将对应的实例，进行typechange
                TaskDialog.Show("Result", "Worked");
            }
        }
        public string GetName()
        {
            return "cope the type";
        }
        public void GetNeed(Dictionary<string,ForgeTypeId> userunit,Dictionary<string,string> userdic,List<ElementId> checkedids,ElementId typeid,List<string> allnames)
        {
            _userdic = userdic;   
            _userunit = userunit;
            _checkedelementids = checkedids;
            _typeId = typeid;
        }
        
        
    }
    public class SelectedShow : IExternalEventHandler
    {
        private List<ElementId> _checkedelementids;
        public void Execute(UIApplication app)
        {
            Autodesk.Revit.DB.Document doc = app.ActiveUIDocument.Document;
            Selection seclection =app.ActiveUIDocument.Selection;
            using (Transaction trans = new Transaction(doc, "show the selectedd"))
            {
                trans.Start();
                seclection.SetElementIds(_checkedelementids);
                trans.Commit();
            }
        }
        public string GetName()
        {
            return "show the selected";
        }
        public void GetSelectedId(List<ElementId> selectedids)
        {
           
            _checkedelementids = selectedids;
        }
    }
    public class StraightChange:IExternalEventHandler
    {
        private List<ElementId> _checkedelementids;
        private ElementId _typeId;
        public void Execute(UIApplication app)
        {
            Autodesk.Revit.DB.Document doc = app.ActiveUIDocument.Document;
            using(Transaction trans = new Transaction(doc,"straightly change"))
            {
                trans.Start();
                foreach (ElementId id in _checkedelementids)
                {
                    FamilySymbol choosedSymbol =doc.GetElement(_typeId) as FamilySymbol;
                    choosedSymbol.Activate();
                    FamilyInstance instance = doc.GetElement(id) as FamilyInstance;
                    instance.ChangeTypeId(_typeId);
                }
                
                trans.Commit();
                TaskDialog.Show("Result", "Worked");
            }
        }
        public string GetName()
        {
            return "Straightly change";
        }
        public void GetNeed(List<ElementId> checkedelementids,ElementId typeid)
        {
            _checkedelementids = checkedelementids;
            _typeId = typeid;
        }
    }
}

