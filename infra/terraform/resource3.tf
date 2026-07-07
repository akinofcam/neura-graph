# Resource 3

resource "aws_instance" "resource_3" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-3"
  }
}
