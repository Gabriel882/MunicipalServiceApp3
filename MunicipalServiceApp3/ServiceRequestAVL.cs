using MunicipalServiceApp3;

namespace MunicipalServiceApp3
{
	public class ServiceRequestAVL
	{
		private class Node
		{
			public ServiceRequest Request;
			public Node Left, Right;
			public int Height;

			public Node(ServiceRequest request)
			{
				Request = request;
				Left = Right = null;
				Height = 1;
			}
		}

		private Node root;

		public ServiceRequestAVL()
		{
			root = null;
		}

		private int GetHeight(Node node)
		{
			return node == null ? 0 : node.Height;
		}

		private int GetBalance(Node node)
		{
			return node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
		}

		private Node RightRotate(Node y)
		{
			// Check for null to prevent NullReferenceException
			if (y == null || y.Left == null)
			{
				return y; // No rotation possible, return the current node as is
			}

			// Perform the rotation
			Node x = y.Left;
			Node T2 = x.Right;

			x.Right = y;
			y.Left = T2;

			// Update heights of the nodes involved in the rotation
			y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;
			x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;

			return x; // New root of the rotated subtree
		}



		private Node LeftRotate(Node x)
		{
			Node y = x.Right;
			Node T2 = y.Left;

			y.Left = x;
			x.Right = T2;

			x.Height = Math.Max(GetHeight(x.Left), GetHeight(x.Right)) + 1;
			y.Height = Math.Max(GetHeight(y.Left), GetHeight(y.Right)) + 1;

			return y;
		}

		public void Insert(ServiceRequest request)
		{
			root = InsertRec(root, request);
		}

		private Node InsertRec(Node node, ServiceRequest request)
		{
			if (node == null)
				return new Node(request);

			if (request.RequestID < node.Request.RequestID)
				node.Left = InsertRec(node.Left, request);
			else if (request.RequestID > node.Request.RequestID)
				node.Right = InsertRec(node.Right, request);

			node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
			return Balance(node);
		}

		private Node Balance(Node node)
		{
			int balance = GetBalance(node);

			// Left Left case
			if (balance > 1 && node.Request.RequestID < node.Left.Request.RequestID)
				return RightRotate(node);

			// Right Right case
			if (balance < -1 && node.Request.RequestID > node.Right.Request.RequestID)
				return LeftRotate(node);

			// Left Right case
			if (balance > 1 && node.Request.RequestID > node.Left.Request.RequestID)
			{
				node.Left = LeftRotate(node.Left);
				return RightRotate(node);
			}

			// Right Left case
			if (balance < -1 && node.Request.RequestID < node.Right.Request.RequestID)
			{
				node.Right = RightRotate(node.Right);
				return LeftRotate(node);
			}

			return node;
		}

		public void InOrderTraversal(Action<ServiceRequest> action)
		{
			InOrderTraversalRec(root, action);
		}

		private void InOrderTraversalRec(Node node, Action<ServiceRequest> action)
		{
			if (node != null)
			{
				InOrderTraversalRec(node.Left, action);
				action(node.Request);
				InOrderTraversalRec(node.Right, action);
			}
		}
	}
}
