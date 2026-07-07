# Resource 4

resource "aws_instance" "resource_4" {
  ami           = var.ami_id
  instance_type = "t3.medium"

  tags = {
    Name = "resource-4"
  }
}
