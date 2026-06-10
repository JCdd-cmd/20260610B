using System;
using System.Collections.Generic;
using System.Linq;
using UnifiedAutomation.UaBase;
using UnifiedAutomation.UaClient;

namespace LTN.CS.OpcUa.Core
{
    partial class Client
    {

        //public async Task<List<DataValue>> ReadAllTags(Session session, List<DeviceVariableOPCUAResponse> responses)
        //{
        //    var distinctNodeIds = responses.Select(x => x.NodeID).Distinct().ToList();
        //    var dataValues = ReadDataValues(session, distinctNodeIds);
        //    await Task.CompletedTask;
        //    return dataValues;
        //}

        private bool WriteArrayValue(Session session, string nodeId, dynamic value)
        {
            try
            {
                var nodeToWrite = new WriteValue
                {
                    NodeId = NodeId.Parse(nodeId),
                    AttributeId = Attributes.Value,
                    Value = new DataValue { Value = value }
                };

                session.Write(new List<WriteValue> { nodeToWrite });

                return true;
            }
            catch (Exception e)
            {
                LogException(e, $"WriteValue for {nodeId} got exception!");
                return false;
            }
        }

        private bool WriteValue(Session session, string nodeId, object value)
        {
            try
            {
                var nodeToWrite = new WriteValue
                {
                    NodeId = NodeId.Parse(nodeId),
                    AttributeId = Attributes.Value,
                    Value = new DataValue { Value = TypeUtils.Cast(value, ReadDataType(session, nodeId)) }
                };

                session.Write(new List<WriteValue> { nodeToWrite });

                return true;
            }
            catch (Exception e)
            {
                LogException(e, $"WriteValue for {nodeId} got exception!");
                return false;
            }
        }

        public DataValue ReadDataValue(Session session, string nodeId)
        {
            var nodesToRead = new ReadValueIdCollection
            {
                new ReadValueId
                {
                    NodeId = NodeId.Parse(nodeId),
                    AttributeId = Attributes.Value
                }
            };

            var results = session.Read(nodesToRead, 0, TimestampsToReturn.Neither, null);

            return results.FirstOrDefault();
        }


        public List<DataValue> ReadDataValues(Session session, List<string> nodeIds)
        {
            var nodesToRead = new ReadValueIdCollection();
            foreach (var nodeId in nodeIds)
            {
                var readValueId = new ReadValueId
                {
                    NodeId = NodeId.Parse(nodeId),
                    AttributeId = Attributes.Value
                };

                nodesToRead.Add(readValueId);
            }

            var results = session.Read(nodesToRead, 0, TimestampsToReturn.Neither, null);
            return results;
        }

        private BuiltInType ReadDataType(Session session, string nodeId)
        {
            var nodesToRead = new ReadValueIdCollection
            {
                new ReadValueId
                {
                    NodeId = NodeId.Parse(nodeId),
                    AttributeId = Attributes.DataType
                }
            };

            var results = session.Read(nodesToRead, 0, TimestampsToReturn.Neither, null);

            if (StatusCode.IsGood(results[0].StatusCode))
            {
                return TypeUtils.GetBuiltInType((NodeId)results[0].Value);
            }

            var exception = new Exception($"Read datatype failed for item: {nodeId}");
            LogException(exception, $"Read datatype failed for item: {nodeId}");
            throw exception;
        }
    }
}
