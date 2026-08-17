namespace Persistence.SelectFuncType
{
	public class SelectMax : SelectFunc
	{
		private string _fieldName;

		public SelectMax(string field)
		{
			_fieldName = field;
		}

		public override string GetClause()
		{
			return "Max(" + _fieldName + ")";
		}
	}
}
