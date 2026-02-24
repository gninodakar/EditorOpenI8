using System;
using System.Collections.Generic;
using EditorOpenI8.Models;

namespace EditorOpenI8.Core
{
    public class OIProcedureManager
    {
        // Field separator used by OpenInsight (chr 254)
        private const char FM = '\xFE';

        // Reference to the active OI8 connection
        private readonly OIConnection _conn;

        public OIProcedureManager(OIConnection conn)
        {
            _conn = conn;
        }

        /// <summary>
        /// Returns a list of procedure names from the specified OpenInsight table
        /// </summary>
        public List<string> GetProcedureList(string tableName)
        {
            try
            {
                string response = _conn.CallEditor("GET_LIST", tableName);

                if (string.IsNullOrEmpty(response))
                    return new List<string>();

                return new List<string>(response.Split(FM));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting list from {tableName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Reads a procedure source code from the specified OpenInsight table
        /// </summary>
        public OIProcedure ReadProcedure(string tableName, string procedureName)
        {
            try
            {
                string code = _conn.CallEditor("READ_PROC", tableName, procedureName);

                return new OIProcedure
                {
                    Name = procedureName,
                    TableName = tableName,
                    Code = code,
                    LastModified = DateTime.Now,
                    IsModified = false
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error reading procedure {procedureName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Saves a procedure record back to the OpenInsight table
        /// </summary>
        public bool SaveProcedure(OIProcedure procedure)
        {
            try
            {
                string result = _conn.CallEditor("WRITE_PROC", procedure.TableName, procedure.Name, procedure.Code);
                procedure.IsModified = false;
                return result == "1";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving procedure {procedure.Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Compiles a BASIC+ procedure in OpenInsight
        /// </summary>
        public bool CompileProcedure(string procedureName)
        {
            try
            {
                string result = _conn.CallEditor("COMPILE_PROC", procedureName);
                return result == "1";
            }
            catch (Exception ex)
            {
                throw new Exception($"Error compiling {procedureName}: {ex.Message}");
            }
        }
    }
}