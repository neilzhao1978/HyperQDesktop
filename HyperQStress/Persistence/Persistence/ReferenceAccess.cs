namespace Persistence
{
	public abstract class ReferenceAccess
	{
		protected readonly byte[] _key = new byte[16]
		{
			170, 170, 170, 170, 170, 170, 170, 170, 170, 170,
			170, 170, 170, 170, 170, 170
		};

		protected readonly byte[] _signatureOfEncryptedFiles = new byte[4] { 255, 255, 255, 255 };

		public abstract string SaveItem(string tableName, string columnName, object item, DBField.SaveType saveType, string fileName);

		public abstract object LoadItem(string Reference, DBField.SaveType saveType);

		public abstract bool UpdateItem(object item, string Reference, DBField.SaveType saveType);

		public abstract bool RemoveReference(string Reference);
	}
}
