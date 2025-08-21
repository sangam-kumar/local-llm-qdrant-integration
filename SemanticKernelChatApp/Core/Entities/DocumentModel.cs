using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel.Data;

namespace SemanticKernelChatApp.Core.Entities
{
    public class DocumentModel
    {
        [VectorStoreKey]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [VectorStoreVector(3072)]  // Dimension of llama3.2 embeddings
        public float[] Embedding { get; set; } = Array.Empty<float>();

        [VectorStoreData]
        public string Text { get; set; } = string.Empty;
    }
}
