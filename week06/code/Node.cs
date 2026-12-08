public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // TODO Start Problem 1

        // prevent duplicates from being added to the tree
        if (value == Data)
            return;

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // TODO Start Problem 2
        // check if the value is equal to the current node's data
        if (value == Data)
            return true;

        if (value < Data)
        {
            // check the left subtree
            if (Left is null)
                return false;
            else
                return Left.Contains(value);
        }
        else
        {
            // check the right subtree
            if (Right is null)
                return false;
            else
                return Right.Contains(value);
        }
    }

    public int GetHeight()
    {
        // TODO Start Problem 4
        // check if the current node is null

        // get the height of the left and right subtrees
        var left = Left;
        var right = Right;

         int leftHeight  = (left  is null) ? 0 : left.GetHeight();
         int rightHeight = (right is null) ? 0 : right.GetHeight();

        // return the maximum height of the left and right subtrees

        return 1 + Math.Max(leftHeight, rightHeight);


    }
}