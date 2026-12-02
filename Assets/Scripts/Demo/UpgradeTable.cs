/// <summary> 데모 : UpgradeTable.csv 한 줄 (헤더 ID, 이름, 가격) </summary>
public class UpgradeData : TableData
{
    [CsvField("이름")] public string Name;
    [CsvField("가격")] public int Price;
}

/// <summary> 데모 : Resources/Table/UpgradeTable.csv를 읽는다. </summary>
public class UpgradeTable : TableLoader<UpgradeData>
{
    protected override string TableName => "UpgradeTable";
}
