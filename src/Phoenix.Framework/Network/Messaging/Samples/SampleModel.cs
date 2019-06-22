using System;
using System.Collections.Generic;

namespace Phoenix.Framework.Network.Messaging.Samples
{
    internal class NestedModel : IMessageModel
    {
        private byte _id;
        private string _name;

        public byte ID { get => _id; set => _id = value; }
        public string Name { get => _name; set => _name = value; }

        public bool TryRead(IMessageReader reader)
        {
            if (!reader.TryRead(out _id))
                return false;

            if (!reader.TryRead(out _name))
                return false;

            return true;
        }

        public bool TryWrite(IMessageWriter writer)
        {
            if (!writer.TryWrite(this.ID))
                return false;

            if (!writer.TryWrite(this.Name))
                return false;

            return true;
        }
    }

    internal class SampleModel : IMessageModel
    {
        private int _myValue;
        public int MyValue { get => _myValue; set => _myValue = value; }

        public string MyString { get; set; }
        public DateTime MyStruct { get; set; }

        public NestedModel MyModel { get; set; }
        public List<int> MyValueCollection { get; set; }
        public List<NestedModel> MyModelCollection { get; set; }

        public bool TryRead(IMessageReader reader)
        {
            // read value
            if (!reader.TryRead(out _myValue))
                return false;

            // read struct
            if (!reader.TryRead(out DateTime myDateTime))
                return false;
            this.MyStruct = myDateTime;

            // read strings
            if (!reader.TryRead(out string myString))
                return false;
            this.MyString = myString;

            // read nested model
            if (!reader.TryReadModel(out NestedModel model))
                return false;
            this.MyModel = model;

            // read model list
            if (!reader.TryReadModelCollection(this.MyModelCollection, MessageModelCountType.Short))
                return false;

            // read model enumation
            if (!reader.TryReadModelEnumeration(this.MyModelCollection))
                return false;

            return true;
        }

        public bool TryWrite(IMessageWriter writer)
        {
            // read value
            if (!writer.TryWrite(this.MyValue))
                return false;

            // read struct
            if (!writer.TryWrite(this.MyStruct))
                return false;

            // read strings
            if (!writer.TryWrite(this.MyString))
                return false;

            // read nested model
            if (!writer.TryWriteModel(this.MyModel))
                return false;

            // read model list
            if (!writer.TryWriteModelCollection(this.MyModelCollection, MessageModelCountType.Short))
                return false;

            // read model enumation
            if (!writer.TryWriteModelEnumeration(this.MyModelCollection))
                return false;

            return true;
        }
    }
}